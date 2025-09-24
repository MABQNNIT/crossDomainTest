using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.Foundation.Framework.Security;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public class PersonaSerializer
    {
        public static string Serialize(Persona persona)
        {
            var originalCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("da-dk");

            try
            {
                var model = new PersonaItem
                {
                    Name = persona.Name,
                    MethodInvocattions = persona.BuilderMethodInvocations.Select(x => new MethodInvocattion
                    {
                        MethodId = x.MethodId,
                        Application = x.Application,
                        MethodName = x.MethodName,
                        Description = x.Description,
                        Arguments = x.Parameters.Select(x => new Argument
                        {
                            Name = x.Name,
                            Required = x.Required,
                            Type = x.Type.AssemblyQualifiedName,
                            Value = x.Value?.ToString()
                        }).ToList()
                    }).ToList()
                };

                return JsonSerializer.Serialize(model);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = originalCulture;
            }
        }

        public static Persona Deserialize(string json)
        {
            var model = JsonSerializer.Deserialize<PersonaItem>(json, new JsonSerializerOptions { });

            var originalCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("da-dk");

            try
            {
                return new Persona
                {
                    Name = model.Name,
                    BuilderMethodInvocations = model.MethodInvocattions.Select(x => new BuilderMethodInvocation
                    {
                        MethodId = x.MethodId,
                        Application = x.Application,
                        Description = x.Description,
                        MethodName = x.MethodName,
                        Parameters = x.Arguments.Select(y => new ParameterValue
                        {
                            Name = y.Name,
                            Required = y.Required,
                            Type = Type.GetType(y.Type),
                            Value = GetValue(y.Type, y.Value)
                        }).ToList()
                    }).ToArray()
                };
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = originalCulture;
            }
        }

        private static object? GetValue(string typeString, string? value)
        {
            if (value == null)
            {
                return null;
            }

            Type type = Type.GetType(typeString)!;

            TypeConverter typeConverter = TypeDescriptor.GetConverter(type);

            object? resolvedValue = typeConverter.ConvertFromString(value);

            if (resolvedValue?.GetType().IsEnum == true)
            {
                resolvedValue = (int)resolvedValue;
            }

            if (type == typeof(Guid) || type == typeof(Guid?))
            {
                return resolvedValue?.ToString();
            }

            return resolvedValue;
        }

        private class PersonaItem
        {
            public required string Name { get; init; }
            public required List<MethodInvocattion> MethodInvocattions { get; init; }
        }

        private class MethodInvocattion
        {
            public required string MethodId { get; init; }
            public required string MethodName { get; init; }
            public required StarApplication? Application { get; init; }
            public required string Description { get; init; }
            public required List<Argument> Arguments { get; init; }
        }

        private class Argument
        {
            public required string Name { get; init; }
            public required string Type { get; init; }
            public required string? Value { get; init; }
            public required bool Required { get; init; }
        }
    }
}
