using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace A;

public class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddHttpClient();

        var app = builder.Build();

        app.MapGet("/myapi", async (HttpClient client) =>
        {
            var response = await client.GetAsync("https://eksempel.com/auth");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Results.Ok(content);
            }
            else
            {
                return Results.BadRequest();
            }
        });

        app.Run();
    }
}