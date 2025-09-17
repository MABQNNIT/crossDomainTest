using Star.CrossDomainTest.Infrastructure.Facades.WireMock.ApiClient;
using System.Net.Http;
using System.Net.Http.Json;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

namespace Star.CrossDomainTest.Infrastructure.Facades.WireMock_ext;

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