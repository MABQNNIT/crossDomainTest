using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using System.Security.Cryptography.X509Certificates;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;

public static class ContainerEnvironmentBuilderExtensions
{
    public static IContainerEnvironmentBuilder WithJobSearch(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasJobSearch = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithEksternKommunikation(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasEksternKommunikation = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithEksterneData(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasEksterneData = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithKomposit(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasKomposit = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithTaxonomy(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasTaxonomy = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithBorgerkommunikation(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasBorgerkommunikation = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithVisiteringOgStatus(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasVisiteringOgStatus = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithKontaktforloeb(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasKontaktforloeb = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithBorgerindsats(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasBorgerindsats = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithVirksomhedsindsats(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasVirksomhedsIndsats = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithMatch(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasMatch = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithYdelsesudstilling(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasYdelsesudstilling = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithAuthAccessEngine(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasAuthAccessEngine = true;
        return builder;
    }

    public static IContainerEnvironmentBuilder WithMedlemskabstilknytning(this IContainerEnvironmentBuilder builder)
    {
        builder.ActiveEnvironments.HasMedlemskabstilknytning = true;
        return builder;
    }

    internal static IContainerEnvironmentBuilder WithCustomMockServer<T>(this IContainerEnvironmentBuilder builder, DockerMockedServer<T> component)
        where T : ICustomMockServerEndpoint
    {
        var configPath =
            Path.GetFullPath($"./Mappings/{component.Endpoint.ScriptFolder}/{component.Endpoint.ScriptSubFolder}");
        var mappingFile = Path.Combine(configPath, "mappings.json");

        if (!File.Exists(mappingFile))
        {
            throw new FileNotFoundException(mappingFile);
        }

        var responseFiles = Directory.GetFiles(configPath).Where(x => !x.Equals(mappingFile)).ToArray();
        if (responseFiles.Length == 0)
        {
            throw new FileNotFoundException("Cannot find any response files");
        }

        var keyStore = BuildKeyStore(GetLocalCertificate(), Constants.LocalPfxPassword, "password");
        throw new NotImplementedException();

        //https://hub.docker.com/r/wiremock/wiremock
        //var container = new ContainerBuilder()
        //    .WithNetwork(builder.Context.Network)
        //    .WithImage("wiremock/wiremock:2.32.0-alpine")
        //    .WithName(component.Name)
        //    .WithPortBinding(component.ExternalHttpPort, Constants.WireMockDefaultHttpPort)
        //    .WithExposedPort(component.ExternalHttpPort)
        //    .WithBindMounts(responseFiles)
        //    .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(8080))
        //    .WithBindMount(mappingFile, "/home/wiremock/mappings/mappings.json", AccessMode.ReadWrite)
        //    .WithExposedPort(8443)
        //    .WithPortBinding(component.ExternalHttpsPort, Constants.WireMockDefaultHttpsPort)
        //    .WithCommand("--https-port", Constants.WireMockDefaultHttpsPort.ToString())
        //    .WithCommand("--verbose")
        //    .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
        //    .WithResourceMapping(keyStore, "/home/wiremock/keystore.jks")
        //    .WithCommand("--https-keystore", "/home/wiremock/keystore.jks")
        //    .WithCommand("--keystore-password", "password")
        //    .Build();
        //builder.Context.Containers.Add(container);
        //return builder;
    }

    private static byte[] BuildKeyStore(byte[] certificateBytes, string? certificatePassword, string keyStorePassword)
    {
        var certs = new X509Certificate2Collection
        {
            new(certificateBytes, certificatePassword, X509KeyStorageFlags.Exportable)
        };
        return certs.Export(X509ContentType.Pkcs12, keyStorePassword)!;
    }

    internal static void EnsureOnlyOneInstance<TEndpoint>(this IContainerEnvironmentBuilder builder, Func<IContainerEnvironment, DockerMockedServer<TEndpoint>?> selector)
        where TEndpoint : ICustomMockServerEndpoint
    {
        if (selector(builder.Context.ContainerEnvironment) is not null)
        {
            throw new NotSupportedException("Only one instance of this mock can run");
        }
    }
}
