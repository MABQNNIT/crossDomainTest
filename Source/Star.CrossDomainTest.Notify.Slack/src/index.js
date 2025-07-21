const { WebClient } = require('@slack/web-api');
const { getEnvironmentTestResults } = require('./utils');

const environmentVariables = {
    environments: process.env.ENVIRONMENTS?.split(',') ?? ["t6"],
    testResultsPath: process.env.TEST_RESULTS_PATH,
    slackToken: process.env.SLACK_TOKEN,
    azurePipelineUrl: process.env.AZURE_PIPELINE_URL,
}

const environmentStrategies = {
    stafet: {
        environments: ["t5", "t6", "t10", "t13", "t14", "t15"],
        slackChannelId: "C094PJ90W22", // #miljøsikring-test-stafet
    },
    stable: {
        environments: ["t1", "t2", "t3", "t4", "t7", "t8", "t9", "t11", "t12"],
        slackChannelId: "C091FKLKDAL", // #miljøsikring-test
    }
}

const slackClient = new WebClient(environmentVariables.slackToken);

function getDayMonthYear() {
    const date = new Date();
    return `${date.getDate()}/${date.getMonth() + 1} - ${date.getFullYear()}`;
}

async function getLatestMessages(limit, slackChannelId) {
    const result = await slackClient.conversations.history({
        channel: slackChannelId,
        limit: limit
    });

    return result.messages;
}

function findMessageByText(messages, searchText) {
    return messages.find(msg => msg.text && msg.text.trim().includes(searchText));
}

async function findOrCreateMessage(allMessages, searchText, slackChannelId) {
    const foundMessage = findMessageByText(allMessages, searchText);

    if (foundMessage) {
        return {
            id: foundMessage.ts,
            text: foundMessage.text,
        };
    } else {
        // If message not found, create a new one
        const newMessage = await slackClient.chat.postMessage({
            channel: slackChannelId,
            text: searchText,
        });

        return {
            id: newMessage.ts,
            text: newMessage.message.text,
        };
    }
}

async function main() {
    try {
        let allMessages = {};
        for (const strategy in environmentStrategies) {
            const slackChannelId = environmentStrategies[strategy].slackChannelId;
            allMessages[slackChannelId] = await getLatestMessages(100, slackChannelId);
        }

        const date = getDayMonthYear();

        for (const environment of environmentVariables.environments) {
            // Determine slack channel based on environment strategy
            let slackChannelId;
            for (const strategy in environmentStrategies) {
                if (environmentStrategies[strategy].environments.includes(environment)) {
                    slackChannelId = environmentStrategies[strategy].slackChannelId;
                    break;
                }
            }
            if (!slackChannelId) {
                continue;
            }
            
            const testResult = await getEnvironmentTestResults(`${environmentVariables.testResultsPath}/${environment}/testResults.trx`);

            const searchText = `${environment} - ${date}`;

            const message = await findOrCreateMessage(allMessages[slackChannelId], searchText, slackChannelId);

            const failedTests = testResult.counts.failed > 0;

            // If any tests failed, update message with red circle
            if (failedTests) {
                await slackClient.chat.update({
                    channel: slackChannelId,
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
                    channel: slackChannelId,
                    text: threadMessage,
                    thread_ts: message.id,
                });

            } else {
                // If no tests failed, update message with green circle
                await slackClient.chat.update({
                    channel: slackChannelId,
                    ts: message.id,
                    text: `${searchText} - :large_green_circle:`,
                });

                // Add reply to message with timestamp for the successful tests
                await slackClient.chat.postMessage({
                    channel: slackChannelId,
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