using Star.CrossDomainTest.CodeGenerator.Common;
using Star.CrossDomainTest.CodeGenerator.Domain;
using System.Text;

namespace Star.CrossDomainTest.CodeGenerator.CodeGeneration
{
    internal static class CodeGenerator
    {
        public static IEnumerable<GeneratedCode> Generate(string catalogName, string clientApiNamespace, ICollection<Service> services)
        {
            List<string> serviceNames = services.Select(x => x.Name).Distinct().Order().ToList();

            yield return GenerateRootFacadeWrapper(catalogName, serviceNames);

            foreach (var serviceName in serviceNames)
            {
                List<int> versions = services.Where(x => x.Name == serviceName).Select(x => x.Version).Order().ToList();
                yield return GenerateServiceFacadeWrapper(catalogName, versions, serviceName);
            }

            foreach (var service in services)
            {
                yield return GenerateFacade(catalogName, clientApiNamespace, service);
            }

            yield return GenerateDefaultDataProvider(catalogName, services);

            yield return GenerateEndpointProvider(catalogName, services);
        }

        private static GeneratedCode GenerateEndpointProvider(string catalogName, IEnumerable<Service> services)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("using System;");
            builder.AppendLine("using System.CodeDom.Compiler;");
            builder.AppendLine();
            builder.AppendLine($"namespace Star.CrossDomainTest.Infrastructure.Facades.{catalogName}");
            builder.AppendLine("{");
            builder.AppendLine("    [GeneratedCode(\"Star.CrossDomainTest.CodeGenerator\", null)]");
            builder.AppendLine($"    public interface I{catalogName}EndpointProvider : IEndpointProvider");
            builder.AppendLine("    {");
            builder.AppendLine("    }");
            builder.AppendLine("}");

            string relativePath = $@"{catalogName}\I{catalogName}EndpointProvider.g.cs";
            return new GeneratedCode(relativePath, builder.ToString());
        }

        private static GeneratedCode GenerateDefaultDataProvider(string catalogName, IEnumerable<Service> services)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("using System;");
            builder.AppendLine("using System.CodeDom.Compiler;");
            builder.AppendLine();
            builder.AppendLine($"namespace Star.CrossDomainTest.Infrastructure.Facades.{catalogName}");
            builder.AppendLine("{");
            builder.AppendLine("    [GeneratedCode(\"Star.CrossDomainTest.CodeGenerator\", null)]");
            builder.AppendLine($"    public interface I{catalogName}DefaultDataProvider");
            builder.AppendLine("    {");

            HashSet<string> usedMethodNames = new HashSet<string>();

            foreach (var service in services.OrderBy(x => x.Name).ThenBy(x => x.Version))
            {
                foreach (var operation in service.Operations.OrderBy(x => x.Name))
                {
                    Argument? bodyArgument = GetBodyArgument(operation);

                    if (bodyArgument != null)
                    {
                        string bodyArgumentTypeName = bodyArgument.Type.Format() + "Wrapper";
                        string methodName = $"GetDefaultDataFor{operation.Name}In{service.Name}V{service.Version}Facade";

                        if (!usedMethodNames.Contains(methodName))
                        {
                            builder.AppendLine($"        {service.Name}V{service.Version}Facade.{bodyArgumentTypeName} {methodName}();");
                        }

                        usedMethodNames.Add(methodName);
                    }
                }
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");

            string relativePath = $@"{catalogName}\I{catalogName}DefaultDataProvider.g.cs";
            return new GeneratedCode(relativePath, builder.ToString());
        }

        private static GeneratedCode GenerateFacade(string catalogName, string clientApiNamespace, Service service)
        {
            HashSet<Type> generatedWrapperTypes = new HashSet<Type>();

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("#nullable enable");
            builder.AppendLine("#pragma warning disable CS8618 //Non-nullable property");
            builder.AppendLine("using Microsoft.Extensions.DependencyInjection;");
            builder.AppendLine("using Star.CrossDomainTest.Common.Helpers.TestUtils;");
            builder.AppendLine("using Star.Foundation.Framework.Security;");

            foreach (var codeListType in service.ReferencedCodeListTypes)
            {
                builder.AppendLine($"using {codeListType.Namespace};");
            }

            builder.AppendLine($"using {clientApiNamespace}.V{service.Version}.{service.Name};");
            builder.AppendLine("using System;");
            builder.AppendLine("using System.Collections.Generic;");
            builder.AppendLine("using System.Net.Http;");
            builder.AppendLine("using System.Threading.Tasks;");
            builder.AppendLine("using System.CodeDom.Compiler;");
            builder.AppendLine("using Star.Foundation.Framework.Extensions;");
            builder.AppendLine("using Star.CrossDomainTest.Common.Helpers;");
            builder.AppendLine("using Star.Foundation.ClientApi;");
            builder.AppendLine("using Star.Foundation.CodeLists;");
            builder.AppendLine();
            builder.AppendLine($"namespace Star.CrossDomainTest.Infrastructure.Facades.{catalogName}");
            builder.AppendLine("{");
            builder.AppendLine("    [GeneratedCode(\"Star.CrossDomainTest.CodeGenerator\", null)]");
            builder.AppendLine($"    public partial class {service.Name}V{service.Version}Facade : ServiceFacadeBase<{service.Name}Client>");
            builder.AppendLine("    {");
            builder.AppendLine($"        private readonly I{catalogName}DefaultDataProvider _defaultDataProvider;");
            builder.AppendLine($"        private readonly I{catalogName}EndpointProvider _endpointProvider;");
            builder.AppendLine();
            builder.AppendLine($"        public {service.Name}V{service.Version}Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)");
            builder.AppendLine("        {");
            builder.AppendLine($"            _defaultDataProvider = serviceProvider.GetRequiredService<I{catalogName}DefaultDataProvider>();");
            builder.AppendLine($"            _endpointProvider = serviceProvider.GetRequiredService<I{catalogName}EndpointProvider>();");
            builder.AppendLine("        }");
            builder.AppendLine();

            foreach (var operation in service.Operations.OrderBy(x => x.Name))
            {
                Argument? bodyArgument = GetBodyArgument(operation);
                var exposedArguments = GetExposedArguments(operation).ToArray();
                bool isVoid = operation.ReturnType == typeof(Task);

                var argumentString = string.Join(", ", exposedArguments.Select(x => x.Type.Format() + " " + x.Name));

                builder.AppendLine($"        public async {operation.ReturnType.Format()} {operation.Name}({argumentString})");
                builder.AppendLine("        {");

                if (operation.Arguments.Any(x => x.Name == "civilRegistrationIdentifier"))
                {
                    builder.AppendLine("            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;");
                }

                builder.AppendLine("            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);");
                builder.AppendLine("            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);");

                if (operation.Arguments.Any(x => x.Name == "requestId"))
                {
                    builder.AppendLine("            string requestId = Guid.NewGuid().ToString();");
                }

                if (operation.Arguments.Any(x => x.Name == "cancellationToken"))
                {
                    builder.AppendLine("            CancellationToken cancellationToken = CancellationToken.None;");
                }

                builder.AppendLine();

                builder.AppendLine($"            {(isVoid ? "" : "return ")}await Execute(x => x.{operation.Name}Async({string.Join(", ", operation.Arguments.Select(x => x.Name))}));");
                builder.AppendLine("        }");
                builder.AppendLine();

                if (bodyArgument != null)
                {
                    string bodyArgumentTypeName = bodyArgument.Type.Format() + "Wrapper";

                    if (exposedArguments.Count() > 1)
                    {
                        var nonBodyArgumentString = string.Join(", ", exposedArguments.Where(x => x.Name != bodyArgument.Name).Select(x => x.Type.Format() + " " + x.Name));
                        builder.AppendLine($"        public async {operation.ReturnType.Format()} {operation.Name}({nonBodyArgumentString}, Action<{bodyArgumentTypeName}>? action = null)");
                    }
                    else
                    {
                        builder.AppendLine($"        public async {operation.ReturnType.Format()} {operation.Name}(Action<{bodyArgumentTypeName}>? action = null)");
                    }

                    builder.AppendLine("        {");

                    builder.AppendLine($"            {bodyArgumentTypeName} input = _defaultDataProvider.GetDefaultDataFor{operation.Name}In{service.Name}V{service.Version}Facade();");
                    builder.AppendLine("            action?.Invoke(input);");
                    builder.AppendLine($"            {bodyArgument.Type.Format()} {bodyArgument.Name} = input.Build();");
                    builder.AppendLine();
                    builder.AppendLine($"            {(isVoid ? "" : "return ")}await {operation.Name}({string.Join(", ", exposedArguments.Select(x => x.Name))});");
                    builder.AppendLine("        }");

                    builder.AppendLine();

                    if (!generatedWrapperTypes.Contains(bodyArgument.Type))
                    {
                        var bodyArgumentProperties = bodyArgument.Type.GetProperties();

                        builder.AppendLine($"        public class {bodyArgumentTypeName}");
                        builder.AppendLine("        {");

                        List<string> constructorArgumentNames = bodyArgument.Type.GetConstructors().Single().GetParameters()
                            .Select(x => bodyArgumentProperties.Single(y => y.Name.Equals(x.Name, StringComparison.InvariantCultureIgnoreCase)).Name)
                            .ToList();

                        foreach (var property in bodyArgumentProperties)
                        {
                            builder.AppendLine($"             public {property.PropertyType.Format()} {property.Name} {{ get; set; }}");
                        }

                        builder.AppendLine();
                        builder.AppendLine($"             public {bodyArgument.Type.Format()} Build()");
                        builder.AppendLine("             {");
                        builder.AppendLine($"                 return new {bodyArgument.Type.Format()}({string.Join(", ", constructorArgumentNames)});");
                        builder.AppendLine("             }");
                        builder.AppendLine("        }");
                        builder.AppendLine();

                        generatedWrapperTypes.Add(bodyArgument.Type);
                    }
                }
            }

            builder.AppendLine($"        protected override {service.Name}Client GetServiceClient(HttpClient httpClient) => new {service.Name}Client(httpClient);");
            builder.AppendLine();
            builder.AppendLine($"        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();");
            builder.AppendLine();

            builder.AppendLine("        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)");
            builder.AppendLine("        {");
            builder.AppendLine("            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)");
            builder.AppendLine("        {");
            builder.AppendLine("            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);");
            builder.AppendLine("            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);");
            builder.AppendLine("            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);");
            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");
            builder.AppendLine("#pragma warning restore CS8618 //Non-nullable property");

            string relativePath = $@"{catalogName}\{service.Name}V{service.Version}Facade.g.cs";

            return new GeneratedCode(relativePath, builder.ToString());
        }

        private static IEnumerable<Argument> GetExposedArguments(Operation operation)
        {
            return operation.Arguments
                .Where(x => !x.Name.In("activeOrganisation", "requestUserMetadata", "requestId", "cancellationToken", "civilRegistrationIdentifier"))
                .ToList();
        }

        private static Argument? GetBodyArgument(Operation operation)
        {
            var arguments = GetExposedArguments(operation)
                .Where(x => !x.Type.IsValueType)
                .Where(x => !x.Type.In(typeof(string)))
                .Where(x => x.Type.Name.EndsWith("Dto"))
                .ToList();

            return arguments.SingleOrDefault();
        }

        private static GeneratedCode GenerateServiceFacadeWrapper(string catalogName, ICollection<int> versions, string serviceName)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("using Star.CrossDomainTest.Common.Helpers.TestUtils;");
            builder.AppendLine("using Star.Foundation.Framework.Security;");
            builder.AppendLine("using System;");
            builder.AppendLine("using System.CodeDom.Compiler;");
            builder.AppendLine();
            builder.AppendLine($"namespace Star.CrossDomainTest.Infrastructure.Facades.{catalogName}");
            builder.AppendLine("{");
            builder.AppendLine("    [GeneratedCode(\"Star.CrossDomainTest.CodeGenerator\", null)]");
            builder.AppendLine($"    public partial class {serviceName}Facades");
            builder.AppendLine("    {");
            builder.AppendLine($"        public {serviceName}Facades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)");
            builder.AppendLine("        {");

            foreach (var version in versions)
            {
                builder.AppendLine($"            V{version} = new {serviceName}V{version}Facade(testPerson, securityContext, serviceProvider);");
            }

            builder.AppendLine("        }");
            builder.AppendLine();

            foreach (var version in versions)
            {
                builder.AppendLine($"        public {serviceName}V{version}Facade V{version} {{ get; }}");
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");

            string relativePath = $@"{catalogName}\{serviceName}Facades.g.cs";

            return new GeneratedCode(relativePath, builder.ToString());
        }

        private static GeneratedCode GenerateRootFacadeWrapper(string catalogName, List<string> serviceNames)
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("using Star.CrossDomainTest.Common.Helpers.TestUtils;");
            builder.AppendLine("using Star.Foundation.Framework.Security;");
            builder.AppendLine("using System;");
            builder.AppendLine("using System.CodeDom.Compiler;");
            builder.AppendLine();
            builder.AppendLine($"namespace Star.CrossDomainTest.Infrastructure.Facades.{catalogName}");
            builder.AppendLine("{");
            builder.AppendLine("    [GeneratedCode(\"Star.CrossDomainTest.CodeGenerator\", null)]");
            builder.AppendLine($"    public partial class {catalogName}Facades : IFacades");
            builder.AppendLine("    {");
            builder.AppendLine($"        public {catalogName}Facades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)");
            builder.AppendLine("        {");

            foreach (var serviceName in serviceNames)
            {
                builder.AppendLine($"            {serviceName} = new {serviceName}Facades(testPerson, securityContext, serviceProvider);");
            }

            builder.AppendLine("        }");
            builder.AppendLine();

            foreach (var serviceName in serviceNames)
            {
                builder.AppendLine($"        public {serviceName}Facades {serviceName} {{ get; }}");
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");

            string relativePath = $@"{catalogName}\{catalogName}Facades.g.cs";

            return new GeneratedCode(relativePath, builder.ToString());
        }
    }
}
