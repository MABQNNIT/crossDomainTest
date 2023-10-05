using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Star.Foundation.EventBroker.Shared.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class Extensions
{
    public static string GetValueForDockerImage(this StarApplication application)
    {
        return application switch
        {
            StarApplication.Borgerkommunikation => "borgerkomm", //caused by char-limitations in windows borgerkomunikation has been shortened to borgerkomm,
            ContainerEnvironmentBuilder.FoundationApplication  => "foundation", //this "magic value" is used to mark the special foundation events which are sent from all domains."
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

    public static ContainerBuilder<T, T2, T3> DependsOnExpression<T, T2, T3>(this ContainerBuilder<T, T2, T3> builder, Expression<Func<DatabaseContext?>> expression, [CallerMemberName] string callingMethod = "")
        where T : ContainerBuilder<T, T2, T3>
        where T2 : IContainer
        where T3 : IContainerConfiguration
    {
        DatabaseContext? context = expression.Compile()();
        CheckContainer(context, expression, callingMethod);
        builder = builder.DependsOn(context?.Access.Container);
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
            throw new ArgumentException($"Cannot execute {callingMethod} as dependent container {containerName} is not initialized");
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

    public static ContainerBuilder<T, T2, T3> AddEventBrokerConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, Func<string, string> containerNameFunc)
            where T : ContainerBuilder<T, T2, T3>
            where T2 : IContainer
            where T3 : IContainerConfiguration
    {
        var config = GetRabbitMqConfiguration(containerNameFunc("myrabbitMq.star.localhost"));
        return container
            .WithEnvironment("RabbitMq__HostName", config.HostName)
            .WithEnvironment("RabbitMq__UserName", config.UserName)
            .WithEnvironment("RabbitMq__Password", config.Password)
            .WithEnvironment("RabbitMq__VirtualHost", config.VirtualHost)
            .WithEnvironment("RabbitMq__ConcurrentMessageLimit", "1")
            .WithEnvironment("RabbitMq__PrefetchCount", "1");
    }

    public static RabbitMqConfiguration GetRabbitMqConfiguration(string host)
    {
        return new RabbitMqConfiguration
        {
            UserName = "guest",
            Password = "guest",
            VirtualHost = "/",
            HostName = host
        };
    }

    public static ContainerBuilder<T, T2, T3> AddLogConfiguration<T, T2, T3>(this ContainerBuilder<T, T2, T3> container, string servicename)
       where T : ContainerBuilder<T, T2, T3>
       where T2 : IContainer
       where T3 : IContainerConfiguration
    {
        return container
            .WithEnvironment("LOG_FILE_PATH", $"starlogs/{servicename}.log")
            .WithEnvironment("LOG_ENVIRONMENT_NAME", "Development")
            .WithEnvironment("LOG_MINIMUM_LEVEL", "Debug")
            .WithEnvironment("LOG_SILENT_FAIL", "false");
    }

    public static string GetConnectionString(this DatabaseContext db, bool isLocalhost)
    {
        return GetConnectionString(db, isLocalhost, x => x.AppCredential);
    }

    public static string GetConnectionString(this DatabaseContext db, bool isLocalhost, Func<UsernamePasswordSet, UsernamePassword?> selector)
    {
        UsernamePassword? credentials = selector(db.Credentials);
        if (credentials is null)
        {
            throw new ArgumentNullException("Cannot identify credentials", nameof(credentials));
        }

        string server = isLocalhost ? $".,{db.Access.ExternalPort}" : $"{db.Access.ContainerName},1433";
        return $@"Server={server};Database={db.DatabaseName}; User Id={credentials.UserName}; Password={credentials.Password};Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
}