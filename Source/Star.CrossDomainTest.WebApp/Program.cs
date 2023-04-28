using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.WebApp.Data;

namespace Star.CrossDomainTest.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();
            builder.Services.AddSingleton<WeatherForecastService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            //StartContainers();

            app.Run();
        }

        private static void StartContainers()
        {
            var environment = new ContainerEnvironmentBuilder()
                .WithInit()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithJobSearchEventReceiver()
                .Build();

            environment.StartAll().GetAwaiter().GetResult();

            new ProfileDataBuilder(Constants.GetProfileDataConnectionString(true)).Build(Constants.ModerniseringFunktionscertifikatFid);
        }
    }
}