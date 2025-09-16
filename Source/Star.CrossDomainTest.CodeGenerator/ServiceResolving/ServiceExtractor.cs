using Star.CrossDomainTest.CodeGenerator.Domain;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.CodeGenerator.ServiceResolving
{
    internal static class ServiceExtractor
    {
        public static IEnumerable<Service> ExtractServices(Assembly assembly)
        {
            var clientTypes = assembly.GetExportedTypes().Where(x => x.Name.EndsWith("Client"))
                .Where(x => !x.Namespace!.Contains(".VV"))
                .Where(x => x.IsClass)
                .ToArray();

            foreach (var clientType in clientTypes)
            {
                yield return ExtractService(clientType);
            }
        }

        private static Service ExtractService(Type clientType)
        {
            string name = clientType.Name.Replace("Client", string.Empty);
            int version = ExtractVersionNumber(clientType);
            var operations = ExtractOperations(clientType)
                .GroupBy(GetComparableMethodSignature)
                .Select(ChooseMostRelevantOperation)
                .ToList();

            return new Service(name, version, operations);
        }

        private static string GetComparableMethodSignature(Operation operation)
        {
            var comparableArguments = operation.Arguments
                .OrderBy(x => x.Name)
                .Where(x => x.Type != typeof(CancellationToken))
                .Where(x => x.Name != "activeOrganisation")
                .Where(x => x.Name != "requestUserMetadata")
                .ToList();

            return $"{operation.Name}({string.Join(",", comparableArguments.Select(x => x.Name))})";
        }

        private static bool ContainsSecurityHeaders(Operation operation)
        {
            bool containsActiveOrganisation = operation.Arguments.Any(x => x.Name == "activeOrganisation");
            bool containsRequestUserMetadata = operation.Arguments.Any(x => x.Name == "requestUserMetadata");
            return containsActiveOrganisation && containsRequestUserMetadata;
        }

        private static bool ContainsCancellationToken(Operation operation)
        {
            return operation.Arguments.Any(x => x.Type == typeof(CancellationToken));
        }

        private static Operation ChooseMostRelevantOperation(IEnumerable<Operation> operations)
        {
            var result = operations.Where(ContainsSecurityHeaders).FirstOrDefault(ContainsCancellationToken);

            if (result is null)
            {
                result = operations.FirstOrDefault(ContainsSecurityHeaders);
            }

            if (result is null)
            {
                result = operations.First();
            }

            return result;
        }

        private static IEnumerable<Operation> ExtractOperations(Type clientType)
        {
            var methods = clientType.GetInterfaces().Single().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                Operation operation = ExtractOperation(method);

                if (operation.Arguments.LastOrDefault()?.Type != typeof(CancellationToken)
                    && operation.Arguments.Any(x => x.Name == "activeOrganisation"))
                {
                    yield return operation;
                }
            }
        }

        private static Operation ExtractOperation(MethodInfo method)
        {
            string name = method.Name.Replace("Async", string.Empty);
            var arguments = method.GetParameters()
                .Select(x => new Argument(x.Name, x.ParameterType))
                .ToList();

            var referencedCodeListTypes = ExtractCodeListTypes(arguments, method.ReturnType).ToList();

            return new Operation(name, method.ReturnType, arguments, referencedCodeListTypes);
        }

        private static int ExtractVersionNumber(Type clientType)
        {
            var match = Regex.Match(clientType.Namespace!, @"\.V(\d+)\.");
            if (!match.Success)
            {
                throw new Exception($"Unable to resolve version number for {clientType.FullName}");
            }
            return int.Parse(match.Groups[1].Value);
        }

        private static IEnumerable<Type> ExtractCodeListTypes(IEnumerable<Argument> aarguments, Type returnType)
        {
            List<Type> codeListTypes = new List<Type>();
            foreach (var argument in aarguments)
            {
                codeListTypes.AddRange(CodeListResolver.GetCodeListTypes(argument.Type));
            }
            codeListTypes.AddRange(CodeListResolver.GetCodeListTypes(returnType));
            return codeListTypes.Distinct().ToList();
        }
    }
}