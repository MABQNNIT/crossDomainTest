const fs = require('fs');
const xml2js = require('xml2js');


// Read trx file
function getTrxFileContent(trxFilePath) {
    return new Promise((resolve, reject) => {
        fs.readFile(trxFilePath, 'utf8', (err, data) => {
            if (err) {
                reject(err);
            } else {
                resolve(data);
            }
        });
    });
}

// Parse trx file
function parseTrxFile(trxFileContent) {
    return new Promise((resolve, reject) => {
        xml2js.parseString(trxFileContent, (err, result) => {
            if (err) {
                reject(err);
            } else {
                resolve(result);
            }
        });
    });
}

// Format duration
function formatDuration(ms) {
    const totalSeconds = Math.floor(ms / 1000);
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = totalSeconds % 60;
    return `${minutes}m ${seconds}s`;
}

// Format date time
function formatDateTime(dateString) {
    const date = new Date(dateString);
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');
    return `${hours}:${minutes}:${seconds}`;
}

function formatTestResults(parsedTrxFile) {

    const testDefinitions = parsedTrxFile.TestRun.TestDefinitions[0].UnitTest.map(testDefinition => {
        return {
            id: testDefinition["$"].id,
            owners: testDefinition.Owners[0].Owner.map(owner => owner["$"].name),
        }
    });

    const testResults = parsedTrxFile.TestRun.Results[0].UnitTestResult.map(testResult => {
        const testId = testResult["$"].testId;

        const testDefinition = testDefinitions.find(testDefinition => testDefinition.id === testId);

        let error = null;

        if(testResult["$"].outcome === "Failed" && "ErrorInfo" in testResult.Output[0]) {
            error = {
                message: testResult.Output[0].ErrorInfo[0].Message[0],
                stackTrace: testResult.Output[0].ErrorInfo[0].StackTrace[0],
            }
        }

        return {
            id: testId,
            name: testResult["$"].testName,
            time: {
                start: formatDateTime(testResult["$"].startTime),
                end: formatDateTime(testResult["$"].endTime),
                duration: formatDuration(Date.parse(testResult["$"].endTime) - Date.parse(testResult["$"].startTime)),
            },
            result: testResult["$"].outcome,
            owners: testDefinition.owners,
            error
        }
    });
    
    // Get the trx file time
    const trxTimes = parsedTrxFile.TestRun.Times[0]["$"];
    const trxCounters = parsedTrxFile.TestRun.ResultSummary[0].Counters[0]["$"];

    return {
        time: {
            start: formatDateTime(trxTimes.start),
            end: formatDateTime(trxTimes.finish),
            duration: formatDuration(Date.parse(trxTimes.finish) - Date.parse(trxTimes.start)),
        },
        counts: {
            total: Number(trxCounters.total),
            passed: Number(trxCounters.passed),
            failed: Number(trxCounters.failed),
            skipped: Number(trxCounters.total - trxCounters.executed),
        },
        tests: testResults
    };
}


async function getEnvironmentTestResults(testResultsPath) {
    // Perapre test results for environment
    const trxFileContent = await getTrxFileContent(testResultsPath);
    const parsedTrxFile = await parseTrxFile(trxFileContent);

    return formatTestResults(parsedTrxFile);
}

module.exports = {
    getEnvironmentTestResults,
}