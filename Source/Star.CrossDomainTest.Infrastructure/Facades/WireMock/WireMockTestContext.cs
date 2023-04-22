using System;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock.ApiClient;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Facades.WireMock;

public class WireMockTestContext 
{
    private readonly IServiceProvider _serviceProvider;
    private readonly CustomMockServerEndpoint _endpoint;

    public WireMockTestContext(IServiceProvider serviceProvider, CustomMockServerEndpoint endpoint)
    {
        _serviceProvider = serviceProvider;
        _endpoint = endpoint;
    }

    //Fully documented here: https://wiremock.org/docs/api/ and in https://wiremock.org/assets/js/wiremock-admin-api.json
    public async Task<ApiResponse> GetRequests()
    {
        var httpClient = _serviceProvider.GetRequiredService<IHttpClientFactory>().CreateClient();
        httpClient.BaseAddress = _endpoint.ToLocalHttpEndpoint();
        return (await httpClient.GetFromJsonAsync<ApiResponse>("__admin/requests"))!;
    }
}