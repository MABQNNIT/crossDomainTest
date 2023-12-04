using System.Net.Http;
using System.Net.Mime;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class RabbitUsersCreator : IWaitUntil
{
    private readonly int _portManagementUi;

    public RabbitUsersCreator(int portManagementUi)
    {
        _portManagementUi = portManagementUi;
    }

    public async Task<bool> UntilAsync(IContainer container)
    {
        await CreateRabbitMqUsers(_portManagementUi);
        return true;
    }

    private static async Task CreateRabbitMqUsers(int port)
    {
        await Task.Delay(300);
        RabbutUser[] data =
        { 
            //Tags: "administrator", "management", "policymaker", "monitoring", "impersonator"
            new(Constants.RabbitMqPublisherUser, "administrator", ".*", ".*", ".*"),
            new(Constants.RabbitMqSubscriberUser, "administrator", ".*", ".*", ".*")
        };

        using var httpClient = new System.Net.Http.HttpClient();
        var rabbitMqManagementApiUrl = $"http://localhost:{port}";
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String("guest:guest"u8.ToArray()));

        foreach (var tuple in data)
        {
            //Create user
            TestcontainersSettings.Logger.LogInformation($"Create user: '{tuple.Credentials.UserName}' on '{rabbitMqManagementApiUrl}'");
            var userCreationPayload = new { password = tuple.Credentials.Password, tags = tuple.Tags };
            var content = new StringContent(JsonSerializer.Serialize(userCreationPayload), Encoding.UTF8, MediaTypeNames.Application.Json);
            (await httpClient.PutAsync($"{rabbitMqManagementApiUrl}/api/users/{tuple.Credentials.UserName}", content)).EnsureSuccessStatusCode();

            //Grant access to vhost
            TestcontainersSettings.Logger.LogInformation($"Grant vhost for '{tuple.Credentials.UserName}' on '{rabbitMqManagementApiUrl}'");
            var permissionPayload = new { configure = tuple.Configure, write = tuple.Write, read = tuple.Read };
            var content2 = new StringContent(JsonSerializer.Serialize(permissionPayload), Encoding.UTF8, MediaTypeNames.Application.Json);
            (await httpClient.PutAsync($"{rabbitMqManagementApiUrl}/api/permissions/%2F/{tuple.Credentials.UserName}", content2)).EnsureSuccessStatusCode();
        }
    }
}