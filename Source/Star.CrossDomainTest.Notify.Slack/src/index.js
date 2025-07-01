
const { WebClient } = require('@slack/web-api');
const { getEnvironmentTestResults } = require('./utils');

const environmentVariables = {
    environments: process.env.ENVIRONMENTS?.split(',') ?? ["t6"],
    testResultsPath: process.env.TEST_RESULTS_PATH,
    slackToken: process.env.SLACK_TOKEN,
    slackChannelId: process.env.SLACK_CHANNEL_ID,
    azurePipelineUrl: process.env.AZURE_PIPELINE_URL,
}

const slackClient = new WebClient(environmentVariables.slackToken);

function getDayMonthYear() {
    const date = new Date();
    return `${date.getDate()}/${date.getMonth() + 1} - ${date.getFullYear()}`;
}

async function getLatestMessages(limit, oldestTimestamp) {
    const result = await slackClient.conversations.history({
        channel: environmentVariables.slackChannelId,
        limit: limit,
        oldest: oldestTimestamp,
    });

    return result.messages;
}

function findMessageByText(messages, searchText) {
    return messages.find(msg => msg.text && msg.text.trim().includes(searchText));
}

async function findOrCreateMessage(allMessages, searchText) {
    const foundMessage = findMessageByText(allMessages, searchText);

    if (foundMessage) {
        return {
            id: foundMessage.ts,
            text: foundMessage.text,
        };
    } else {
        // If message not found, create a new one
        const newMessage = await slackClient.chat.postMessage({
            channel: environmentVariables.slackChannelId,
            text: searchText,
        });

        return {
            id: newMessage.ts,
            text: newMessage.message.text,
        };
    }
}

function getUnixTimestamp(daysAgo) {
    const date = new Date();
    date.setDate(date.getDate() - daysAgo);
    return Math.floor(date.getTime() / 1000);
}

async function main() {
    try {
        const unixTimestamp = getUnixTimestamp(1);

        const allMessages = await getLatestMessages(100, unixTimestamp);

        const date = getDayMonthYear();

        for (const environment of environmentVariables.environments) {
            const testResult = await getEnvironmentTestResults(`${environmentVariables.testResultsPath}/${environment}/testResults.trx`);

            const searchText = `${environment} - ${date}`;

            const message = await findOrCreateMessage(allMessages, searchText);

            const failedTests = testResult.counts.failed > 0;

            // If any tests failed, update message with red circle
            if (failedTests) {
                await slackClient.chat.update({
                    channel: environmentVariables.slackChannelId,
                    ts: message.id,
                    text: `${searchText} - :red_circle:`,
                });

                const failedTestDetails = testResult.tests
                .filter(t => t.result === "Failed")
                .map(t => `• *[${t.owners.join(", ")}] ${t.name}*: ${t.error?.message || "No error message"}\n`)
                .join('');

                let threadMessage = `${testResult.time.start} - ${testResult.time.end} - :red_circle:`;

                if (failedTestDetails) {
                    threadMessage += `\n*Fejl:*\n${failedTestDetails}`;
                }

                if (environmentVariables.azurePipelineUrl) {
                    threadMessage += `\n<${environmentVariables.azurePipelineUrl}|Se pipeline>`;
                }

                // Add reply to message with timestamp for the failed tests
                await slackClient.chat.postMessage({
                    channel: environmentVariables.slackChannelId,
                    text: threadMessage,
                    thread_ts: message.id,
                });

            } else {
                // If no tests failed, update message with green circle
                await slackClient.chat.update({
                    channel: environmentVariables.slackChannelId,
                    ts: message.id,
                    text: `${searchText} - :large_green_circle:`,
                });

                // Add reply to message with timestamp for the successful tests
                await slackClient.chat.postMessage({
                    channel: environmentVariables.slackChannelId,
                    text: `${testResult.time.start} - ${testResult.time.end} - :large_green_circle: \nAlle tests kørte uden fejl\n<${environmentVariables.azurePipelineUrl}|Se pipeline>`,
                    thread_ts: message.id,
                });
            }
        }
    
    } catch (err) {
        console.error(err);
    }
}

main();