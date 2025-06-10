using System.Net.Http;
using System.Net.Mime;

namespace Star.CrossDomainTest.Infrastructure.Reporting;

//https://app.slack.com/block-kit-builder/T5N0SR1K8#%7B%22blocks%22:%5B%5D%7D
public class SlackNotifier : INotifier
{
    private readonly string _slackUrl;

    public SlackNotifier(string slackUrl)
    {
        _slackUrl = slackUrl;
    }

    public async Task Notify(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            throw new ArgumentException("Text må ikke være tom.", nameof(markdown));

        // Byg payload-objektet – JsonSerializer klarer alle escaping-behov
        var payload = new
        {
            blocks = new[]
            {
                new
                {
                    type = "section",
                    text = new
                    {
                        type = "mrkdwn",
                        text = markdown
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(payload);

        using var client = new HttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, _slackUrl)
        {
            Content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json)
        };

        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}