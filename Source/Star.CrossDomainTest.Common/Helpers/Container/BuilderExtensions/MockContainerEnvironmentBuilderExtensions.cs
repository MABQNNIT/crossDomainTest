using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class MockContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithMockServerWebHook(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            var webhookSeed = ContainerEnvironment.GenerateRandomSeed();

            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName($"webhook{webhookSeed}1"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName($"webhook{webhookSeed}2"));

            var webhook = new DockerMockedServer<WebHookMockServerEndpoint>(builder.Context.GetName($"webhook{webhookSeed}"), httpPort,
                httpsPort, new WebHookMockServerEndpoint(scriptSubFolder));
            builder.Context.ContainerEnvironment.Webhooks.Add(webhook);
            return builder.WithCustomMockServer(webhook);
        }

        public static IContainerEnvironmentBuilder WithMockServerDawa(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.Dawa);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("dawa1"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("dawa2"));

            builder.Context.ContainerEnvironment.Dawa = new DockerMockedServer<DawaMockServerEndpoint>(builder.Context.GetName("dawa"), httpPort,
                httpsPort, new DawaMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.Dawa);
        }

        public static IContainerEnvironmentBuilder WithMockServerDfdg(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.Dfdg);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("dfdg-http"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("dfdg-https"));

            builder.Context.ContainerEnvironment.Dfdg = new DockerMockedServer<DfdgMockServerEndpoint>(builder.Context.GetName("dfdg"), httpPort,
                httpsPort, new DfdgMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.Dfdg);
        }

        public static IContainerEnvironmentBuilder WithMockServerJobnet(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.JobnetData);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("jobnet-http"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("jobnet-https"));

            builder.Context.ContainerEnvironment.JobnetData = new DockerMockedServer<JobnetMockServerEndpoint>(builder.Context.GetName("jobnet"), httpPort,
                httpsPort, new JobnetMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.JobnetData);
        }

        public static IContainerEnvironmentBuilder WithMockServerLegacy(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.Legacy);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("legacy-http"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("legacy-https"));

            builder.Context.ContainerEnvironment.Legacy = new DockerMockedServer<LegacyMockServerEndpoint>(builder.Context.GetName("legacy"), httpPort,
                httpsPort, new LegacyMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.Legacy);
        }

        public static IContainerEnvironmentBuilder WithMockServerAnkiroSearch(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.AnkiroSearch);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("ankiro-search-http"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("ankiro-search-https"));

            builder.Context.ContainerEnvironment.AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(
                builder.Context.GetName("ankiro-search"), httpPort, httpsPort, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.AnkiroSearch);
        }

        public static IContainerEnvironmentBuilder WithMockServerAnkiroManagement(this IContainerEnvironmentBuilder builder, string scriptSubFolder)
        {
            builder.EnsureOnlyOneInstance(x => x.AnkiroManagement);
            var httpPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("ankiro-management-http"));
            var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(builder.Context.GetName("ankiro-management-https"));

            builder.Context.ContainerEnvironment.AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(
                builder.Context.GetName("ankiro-management"), httpPort, httpsPort, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
            return builder.WithCustomMockServer(builder.Context.ContainerEnvironment.AnkiroManagement);
        }

    }
}
