using Star.CrossDomainTest.Infrastructure.Facades.WireMock.ApiClient;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using System.Net.Http;
using System.Net.Http.Json;

namespace Star.CrossDomainTest.Infrastructure.Facades.WireMock;

public class WireMockTestContext
{
    private readonly IHttpClientFactory _factory;
    private readonly ILocalEndpoint _endpoint;

    public WireMockTestContext(IHttpClientFactory factory, ILocalEndpoint endpoint)
    {
        _factory = factory;
        _endpoint = endpoint;
    }

    //Fully documented here: https://wiremock.org/docs/api/ and in https://wiremock.org/assets/js/wiremock-admin-api.json
    public async Task Verify(Action<ApiResponse> action)
    {
        var httpClient = _factory.CreateClient();
        httpClient.BaseAddress = new Uri(_endpoint.ToLocalHttpEndpoint());

        ApiResponse response = (await httpClient.GetFromJsonAsync<ApiResponse>("__admin/requests"))!;
        action(response);
    }

    public async Task ClearRequestLog()
    {
        var httpClient = _factory.CreateClient();
        httpClient.BaseAddress = new Uri(_endpoint.ToLocalHttpEndpoint());

        await httpClient.DeleteAsync("__admin/requests");        
    }
}