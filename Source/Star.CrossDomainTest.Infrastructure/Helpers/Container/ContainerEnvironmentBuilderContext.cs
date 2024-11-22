using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironmentBuilderContext
{
    internal ContainerEnvironmentBuilderContext()
    {
        Network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(GetName("cross-domain-test-network", false))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .Build();

        //For at sikre at alle containers har ssl certifikater og trust mellem hindanden opsætter vi et store some vi populerer med InitContainer der deles mellem all containers
        SslTrustStore = new VolumeBuilder()
            .WithName(GetName("cross-domain-test-ssl-trust-store", false))
            .Build();
    }

    internal const string
        SecretTaxo = "FIG58wIi2zq2VD93",
        SecretYdelsesudstilling = "FIG58wIi2zq2VD94",
        SecretKomposit = "FIG58wIi2zq2VD95",
        SecretEksterneData = "FIG58wIi2zq2VD96",
        SecretJobSearch = "FIG58wIi2zq2VD97",
        SecretVirksomhedsindsats = "FIG58wIi2zq2VD98",
        SecretMatch = "FIG58wIi2zq2VD99",
        SecretKontaktforloeb = "FIG58wIi2zq2VD100",
        SecretEksternKommunikation = "FIG58wIi2zq2VD101",
        SecretBorgerindsats = "FIG58wIi2zq2VD102",
        SecretBorgerkommunikation = "FIG58wIi2zq2VD103",
        SecretVisiteringOgStatus = "FIG58wIi2zq2VD104";

    internal List<StarApplication> Applications { get; } = new();
    internal HashSet<string> BuiltDependencies { get; } = new();
    internal ContainerEnvironment ContainerEnvironment { get; } = new();
    internal List<IContainer> Containers { get; } = new();
    internal List<DatabaseSeed> DatabaseSeeds { get; } = new();
    internal List<DatabaseFiles> DataFilesList { get; } = new();
    internal List<Action<IEnumerable<StarApplication>>> EventReceiverActions { get; } = new();
    internal INetwork Network { get; }
    internal IVolume SslTrustStore { get; }
    internal IContainer? InitContainer { get; set; }
    internal bool NetworkCreated { get; set; }
    internal bool SslTrustStoreCreated { get; set; }
    internal bool IsIamInitialized { get; set; } = false;
    internal IContainerEnvironmentCustomizations Customizations { get; set; } = new ContainerEnvironmentCustomizations();

    internal string GetName(string containerName, bool addDomainSuffix)
    {
        return ContainerEnvironment.GetEnvironmentCode() + "-" + containerName +
               (addDomainSuffix ? ".star.localhost" : string.Empty);
    }

    internal string GetName(string containerName)
    {
        return GetName(containerName, true);
    }
}
