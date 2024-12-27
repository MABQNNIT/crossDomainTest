namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class LssContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithLss(this IContainerEnvironmentBuilder builder)
        {
            throw new NotSupportedException("LSS is dependent on AMPortalen which is not supported on starlight kit");
            //var container = new WebAppBuilder()
            //    .DependsOnExpression(() => builder.Context.InitContainer)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.JobSearch.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.EksternKommunikation.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.Ydelsesudstilling.WebApi)
            //    //.DependsOnExpression(() => Variables._containerEnvironment.Taxonomy.WebApi)  //TODO: wait for this to be included correctly in crossdomaintest (NOT "Legacy")
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.Kontaktforloeb.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.Borgerkommunikation.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.VirksomhedsIndsats.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.EksterneData.WebApi)
            //    .DependsOnExpression(() => builder.Context.ContainerEnvironment.Borgerindsats.WebApi)
            //    .WithImage("starplatform.azurecr.io/lss-webapp:latest-stable")
            //    .AddLogConfiguration("lss")
            //    .WithName(builder.Context.GetName("lss-webapp"))
            //    .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            //    .WithNetwork(builder.Context.Network)
            //    .WithEnvironment("IgnoreClientCertificate", "true")
            //    .WithEnvironment("AppSettings__LoginPath", "/Security/SamlReceiver")
            //    .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            //    .WithEnvironment("ClientCertPassword", Constants.LSSClientCertInfo.Password)
            //    .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSClientCertInfo.SubjectName)
            //    .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
            //    .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
            //    .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            //    .WithEnvironment("AppSettings__WcfServiceAddress", builder.Context.ContainerEnvironment.Dfdg!.ToDockerHttpsEndpoint(false))
            //    .WithEnvironment("AppSettings__JobSearch.BaseUrl",
            //        builder.Context.ContainerEnvironment.JobSearch.WebApi!.ToDockerHttpsEndpoint())
            //    .WithEnvironment("AppSettings__Ydelsesudstilling.BaseUrl", "https://" + builder.Context.GetName("ydelsesudstilling-webapi"))
            //    .WithEnvironment("AppSettings__Taxonomy.BaseUrl",
            //        "http://" + builder.Context.ContainerEnvironment.Legacy!.ToDockerHttpEndpoint(false))
            //    .WithEnvironment("AppSettings__Kontaktforloeb.BaseUrl", "https://" + builder.Context.GetName("kontaktforloeb-webapi"))
            //    .WithEnvironment("AppSettings__Eksternkommunikation.BaseUrl",
            //        "https://" + builder.Context.GetName("eksternkommunikation-webapi"))
            //    .WithEnvironment("AppSettings__Borgerkommunikation.BaseUrl",
            //        "https://" + builder.Context.GetName("borgerkommunikation-webapi"))
            //    .WithEnvironment("AppSettings__Virksomhedsindsats.BaseUrl",
            //        "https://" + builder.Context.GetName("virksomhedsindsats-webapi"))
            //    .WithEnvironment("AppSettings__VisiteringOgStatus.BaseUrl",
            //        "https://" + builder.Context.GetName("visiteringogstatus-webapi"))
            //    .WithEnvironment("AppSettings__Borgerindsats.BaseUrl", "https://" + builder.Context.GetName("borgerindsats-webapi"))
            //    .WithEnvironment("AppSettings__EksterneData.BaseUrl", "https://" + builder.Context.GetName("eksternedata-webapi"))
            //    .WithEnvironment("AppSettings__ExternalSystemUrl.JobnetGodkendelsesModul",
            //        builder.Context.ContainerEnvironment.JobnetData!.ToDockerHttpsEndpoint(false))
            //    .WithPortBinding(PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("lss-webapp")), 443)
            //    .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            //    .WithResourceMapping(GetLssClientCertificate(), "/https/clientcert.pfx")
            //    .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            //    .Build();

            //builder.Context.ContainerEnvironment.Lss = builder.Context.ContainerEnvironment.Lss with { WebApp = container };
            //builder.Context.Containers.Add(container);
            return builder;
        }
    }
}
