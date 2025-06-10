# Purpose
This tool parses data from .trx file from testrun and sends a notification to relevant Slack channel

# Configuration
dotnet run --TrxPath "C:\\Users\\kaspe\\.starlight-kit\\test-results\\cross-domain-test\\testResults.trx" --SlackUrl "https://hooks.slack.com/services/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"  --PipelineUrl "https://dev.azure.com/MyOrg/MyProj/_build/results?buildId=123" --TestEnvironmentName "T67"
