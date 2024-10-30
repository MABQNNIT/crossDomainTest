using Star.Foundation.EventBroker.Shared.Configuration;
using Star.Foundation.Framework.Configuration;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class Extensions
{
    public static ContainerBuilder<T, T2, T3> AddLogConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, string serviceName)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment("LOG_FILE_PATH", "starlogs")
            .WithEnvironment("LOG_FILE_NAME", $"{serviceName}.log")
            .WithEnvironment("LOG_ENVIRONMENT_NAME", "Development")
            .WithEnvironment("LOG_MINIMUM_LEVEL", "Debug")
            .WithEnvironment("LOG_SILENT_FAIL", "false")
            .WithEnvironment("LOG_BLOCK_ASYNC_WHEN_FULL", "true")
            .WithEnvironment("LOG_CONSOLE_MINIMUM_LEVEL", "Debug"); //This must be set to Debug to ensure that event listening system is working
    }

    public static T AddFeatures<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, bool isSit)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        string val = isSit.ToString().ToLower();
        return container
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableJsonConsoleFormat}", "false")
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableFileLogging}", val) //this will be false in SIT production, but to ease troubleshooting we enable it in cross domain test
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableJwtSecurity}", val)
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableUnsecureHttpTraffic}", val)
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableMedlemskabstilknytningsService}", val)
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableJwtTokenValidation}", val)
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableKestrel}", "true") //always use kestrel in crossdomain tests
            .WithEnvironment($"FeatureManagement__{FeatureFlags.UseSerilogForKyndryl}", (!isSit).ToString().ToLower())
            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true");
    }

    public static T AddBatchjobFeatures<T, T2, T3>(this ContainerBuilder<T, T2, T3> container)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableReportingToBatchLogService}", "false");
    }

    public static string GetValueForDockerImage(this StarApplication application)
    {
        return application switch
        {
            StarApplication.Borgerkommunikation => "borgerkomm", //caused by char-limitations in windows borgerkomunikation has been shortened to borgerkomm,
            _ => application.ToString().ToLower()
        };
    }

    public static ContainerBuilder<T, T2, T3> WithEnvironmentIfValueNotNull<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, string name, string? value)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return value is null ? builder : builder.WithEnvironment(name, value);
    }

    public static ContainerBuilder<T, T2, T3> WithEnvironments<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, IDictionary<string, string>? dictionary)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {

        if (dictionary is not null)
        {
            foreach (var item in dictionary)
            {
                builder = builder.WithEnvironment(item.Key, item.Value);
            }
        }

        return builder;
    }

    public static ContainerBuilder<T, T2, T3> WithBindMounts<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, IEnumerable<string> responseFiles)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        foreach (var responseFile in responseFiles)
        {
            builder = builder.WithBindMount(responseFile, $"/home/wiremock/__files/{Path.GetFileName(responseFile)}", AccessMode.ReadWrite);
        }
        return builder;
    }

    internal static ContainerBuilder<T, T2, T3> WithDependency<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, Func<IContainerEnvironmentBuilder> dependency, HashSet<string> builtDependencies)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        string key = dependency.Method.ToString()!;
        if (!builtDependencies.Contains(key))
        {
            dependency();
            builtDependencies.Add(key);
        }


        return builder;
    }

    public static ContainerBuilder<T, T2, T3> DependsOnExpression<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, Expression<Func<DatabaseContext?>> expression, [CallerMemberName] string callingMethod = "")
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        DatabaseContext? context = expression.Compile()();
        CheckContainer(context, expression, callingMethod);
        builder = builder.DependsOn(context?.Server.Container);
        return builder;
    }

    public static ContainerBuilder<T, T2, T3> DependsOnExpression<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, Expression<Func<IContainer?>> expression, [CallerMemberName] string callingMethod = "")
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        IContainer? container = expression.Compile()();
        CheckContainer(container, expression, callingMethod);
        builder = builder.DependsOn(container);
        return builder;
    }

    private static void CheckContainer<T>(T? container, Expression<Func<T?>> expression, string callingMethod)
        where T : class
    {
        if (container is null)
        {
            string containerName = GetContainerName(expression);
            throw new ArgumentException($"Cannot execute '{callingMethod}' because the container '{containerName}' is not initialized");
        }
    }

    private static string GetContainerName<T>(Expression<Func<T?>> expression)
        where T : class
    {
        if (expression.Body is MemberExpression memberExp)
        {
            var className = memberExp.Member.DeclaringType?.Name;
            var propertyName = memberExp.Member.Name;
            return $"{className}.{propertyName}";
        }

        throw new ArgumentException("Expression should represent a member access.");
    }

    public static ContainerBuilder<T, T2, T3> AddEventBrokerPublisherConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container.AddEventBrokerConfiguration(containerNameFunc, Constants.RabbitMqPublisherUser);
    }
    public static ContainerBuilder<T, T2, T3> AddEventBrokerSubscriberConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container.AddEventBrokerConfiguration(containerNameFunc, Constants.RabbitMqSubscriberUser);
    }

    private static ContainerBuilder<T, T2, T3> AddEventBrokerConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc, UsernamePassword credentials)
            where T : ContainerBuilder<T, T2, T3>
            where T2 : IContainer
            where T3 : IContainerConfiguration
    {
        var config = GetRabbitMqConfiguration(containerNameFunc("myrabbitMq"));
        return container
            .WithEnvironment("RabbitMq__HostName", config.HostName)
            .WithEnvironment("RabbitMq__UserName", credentials.UserName)
            .WithEnvironment("RabbitMq__Password", credentials.Password)
            .WithEnvironment("RabbitMq__VirtualHost", config.VirtualHost)
            .WithEnvironment("RabbitMq__ConcurrentMessageLimit", "1")
            .WithEnvironment("RabbitMq__PrefetchCount", "1");
    }

    public static RabbitMqConfiguration GetRabbitMqConfiguration(string host)
    {
        return new RabbitMqConfiguration
        {
            VirtualHost = "/",
            HostName = host,
            //Password = Constants.RabbitMqPublisherUser.Password,
            //UserName = Constants.RabbitMqPublisherUser.UserName
        };
    }

    public static WebApiBuilderBase WithCustomization(this WebApiBuilderBase builder, ContainerEnvironmentName name, IContainerEnvironmentCustomizations customizer)
    {
        return customizer.Apply(name, builder);
    }

    public static ContainerBuilder<T, T2, T3> WithDefaultFeatureFlags<T, T2, T3>(this ContainerBuilder<T, T2, T3> container)
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableElasticApm}", "false")
            .WithEnvironment($"FeatureManagement__{FeatureFlags.UseSerilogForKyndryl}", "false")
            .WithEnvironment("FeatureManagement__EnableJsonConsoleFormat", "true")
            .WithEnvironment("FeatureManagement__EnableFileLogging", "false");
    }
}