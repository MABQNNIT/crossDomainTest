//using Star.AuthAccessEngine.CrossDomainTest;
using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Extensions;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    internal class BuilderMethodExtractor : IBuilderMethodExtractor
    {
        public IEnumerable<BuilderMethodDefinition> Extract(Type builderType)
        {
            return ExtractPrivate(builderType, null);
        }

        private static IEnumerable<BuilderMethodDefinition> ExtractPrivate(Type builderType, StarApplication? application)
        {
            MethodInfo[] methods = GetMethods(builderType);

            foreach (MethodInfo method in methods)
            {
                var parameters = method.GetParameters()
                    .Select(p => new ParameterDefinitionModel
                    {
                        Name = p.Name!,
                        DefaultValue = p.DefaultValue,
                        ParameterType = p.ParameterType,
                        IsNullable = p.IsNullable()
                    })
                    .ToArray();

                string comment = ResolveComment(method);

                Type? subBuilderType = GetSubBuilder(method);
                if (subBuilderType is not null)
                {
                    StarApplication domain = ResolveDomain(subBuilderType);

                    var temp = subBuilderType.GetInterfaces().Last();

                    foreach (var m in ExtractPrivate(temp, domain))
                    {
                        yield return m;
                    }
                }
                else
                {
                    yield return new BuilderMethodDefinition
                    {
                        Name = method.Name,
                        Description = comment,
                        FullName = method.ToString()!,
                        Parameters = parameters,
                        UniqueId = method.ToString()!.Hash(),
                        ParentDomain = application
                    };
                }
            }
        }

        private static StarApplication ResolveDomain(Type type)
        {
            return type switch
            {
                var t when t == typeof(IJobSearchTestPersonCreator) => StarApplication.JobSearch,
                var t when t == typeof(IBorgerindsatsTestPersonCreator) => StarApplication.Borgerindsats,
                var t when t == typeof(IBorgerkommunikationTestPersonCreator) => StarApplication.Borgerkommunikation,
                var t when t == typeof(IEksterneDataTestPersonCreator) => StarApplication.EksterneData,
                var t when t == typeof(IEksternKommunikationTestPersonCreator) => StarApplication.EksternKommunikation,
                var t when t == typeof(IYdelsesudstillingTestPersonCreator) => StarApplication.Ydelsesudstilling,
                var t when t == typeof(IMatchTestPersonCreator) => StarApplication.Match,
                var t when t == typeof(IKontaktforloebTestPersonCreator) => StarApplication.Kontaktforloeb,
                var t when t == typeof(IVisiteringOgStatusTestPersonCreator) => StarApplication.VisiteringOgStatus,
                var t when t == typeof(IVirksomhedsIndsatsTestPersonCreator) => StarApplication.Virksomhedsindsats,
                //var t when t == typeof(ITestIdentityCreator) => StarApplication.AuthAccessEngine,
                _ => throw new NotSupportedException($"Ukendt type: {type.FullName}")
            };
        }

        private static string ResolveComment(MethodInfo method)
        {
            string? comment = method.GetCustomAttribute<DescriptionAttribute>()?.Description;
            return comment ?? string.Empty;
        }

        private static MethodInfo[] GetMethods(Type builderType)
        {
            return builderType
                .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(x => x.Name != "Build")
                .ToArray();
        }

        private static Type? GetSubBuilder(MethodInfo method)
        {
            var parameters = method.GetParameters();
            if (parameters.Length == 1 && parameters[0].ParameterType.IsGenericType)
            {
                if (parameters[0].ParameterType.GetGenericTypeDefinition() == typeof(Action<>))
                {
                    if (parameters[0].ParameterType.GetGenericArguments()[0].Implements<ITestPersonCreator>())
                    {
                        return parameters[0].ParameterType.GetGenericArguments()[0];
                    }
                }
            }

            return null;
        }


        //private static bool IsParameterNullable(ParameterInfo parameter)
        //{
        //    var type = parameter.ParameterType;

        //    // ✅ 1. Nullable value type (int?, DateTime?, etc.)
        //    if (Nullable.GetUnderlyingType(type) != null)
        //        return true;

        //    // ✅ 2. Reference type
        //    if (!type.IsValueType)
        //    {
        //        var nullableAttr = parameter.CustomAttributes
        //            .FirstOrDefault(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.NullableAttribute");

        //        if (nullableAttr != null)
        //        {
        //            var arg = nullableAttr.ConstructorArguments.FirstOrDefault();

        //            if (arg.ArgumentType == typeof(byte) && (byte)arg.Value == 2)
        //                return true; // nullable reference type
        //        }
        //    }

        //    return false; // Not nullable
        //}
    }
}
