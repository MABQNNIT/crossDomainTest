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
            var operations = ExtractOperations(clientType).ToList();

            return new Service(name, version, operations);
        }

        private static IEnumerable<Operation> ExtractOperations(Type clientType)
        {
            var methods = clientType.GetInterfaces().Single().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                Operation operation = ExtractOperation(method);

                if (operation.Arguments.Last().Type != typeof(CancellationToken))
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

            return new Operation(name, method.ReturnType, arguments);
        }

        private static int ExtractVersionNumber(Type clientType)
        {
            Match match = Regex.Match(clientType.Namespace!, @"\.V(\d+)\.");
            if (!match.Success)
            {
                throw new Exception($"Unable to resolve version number for {clientType.FullName}");
            }
            return int.Parse(match.Groups[1].Value);
        }
    }
}