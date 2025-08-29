using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.ComponentModel;
using System.Reflection;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal class PersonaProvider : IPersonaProvider
{
    public Persona GetPersona(Func<DataCatalog, ITestPersonBuilder> func)
    {
        IMockWithInvocations<ITestPersonBuilder> mock = FakeBuilderGenerator.Generate<ITestPersonBuilder>();

        func.Invoke(new FakeDataCatalog(mock.Instance));

        List<BuilderMethodInvocation> builderMethodInvocations = new List<BuilderMethodInvocation>();

        List<MethodInvocation> invocations = mock.GetMethodInvocations();

        foreach (var invocation in invocations)
        {
            if (TryGetSubBuilderInvocations(invocation, out var subBuilderMethodInvocations))
            {
                builderMethodInvocations.AddRange(subBuilderMethodInvocations!);
            }
            else
            {
                builderMethodInvocations.Add(GetBuilderMethodInvocation(invocation, null));
            }
        }

        return PersonaBuilder.BuildPersona(builderMethodInvocations);
    }

    private static bool TryGetSubBuilderInvocations(MethodInvocation invocation, out IEnumerable<BuilderMethodInvocation>? subBuilderMethodInvocations)
    {
        if (invocation.Arguments.Length == 1)
        {
            switch (invocation.Arguments[0])
            {
                case Action<IBorgerindsatsTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Borgerindsats);
                    return true;
                case Action<IJobSearchTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.JobSearch);
                    return true;
                case Action<IBorgerkommunikationTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Borgerkommunikation);
                    return true;
                case Action<IEksternKommunikationTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.EksternKommunikation);
                    return true;
                case Action<IEksterneDataTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.EksterneData);
                    return true;
                case Action<IKontaktforloebTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Kontaktforloeb);
                    return true;
                case Action<IVisiteringOgStatusTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.VisiteringOgStatus);
                    return true;
                case Action<IMatchTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Match);
                    return true;
                case Action<IVirksomhedsIndsatsTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Virksomhedsindsats);
                    return true;
                case Action<IYdelsesudstillingTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Ydelsesudstilling);
                    return true;
                case Action<IMedlemskabstilknytningTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderMethodInvocations(action, StarApplication.Medlemskabstilknytning);
                    break;
            }
        }

        subBuilderMethodInvocations = null;
        return false;
    }


    private static IEnumerable<BuilderMethodInvocation> GetBuilderMethodInvocations<T>(Action<T> action1, StarApplication starApplication) where T : class
    {
        var subBuilderMock = FakeBuilderGenerator.Generate<T>();
        action1.Invoke(subBuilderMock.Instance);

        var subBuilderInvocations = subBuilderMock.GetMethodInvocations();

        foreach (var subBuilderinvocation in subBuilderInvocations)
        {
            yield return GetBuilderMethodInvocation(subBuilderinvocation, starApplication);
        }
    }

    private static BuilderMethodInvocation GetBuilderMethodInvocation(MethodInvocation invocation, StarApplication? application)
    {
        var parameters = invocation.Method.GetParameters();

        return new BuilderMethodInvocation
        {
            MethodName = invocation.Method.Name,
            MethodId = invocation.Method.ToString().Hash(),
            Description = invocation.Method.GetCustomAttribute<DescriptionAttribute>()?.Description,
            Application = application,
            Parameters = invocation.Arguments.Select((x, i) => new ParameterValue
            {
                Name = parameters[i].Name,
                Type = parameters[i].ParameterType,
                Value = GetValue(x),
                Required = parameters[i].IsNullable()
            })
            .ToArray()
        };
    }

    private static object? GetValue(object? input)
    {
        if (input is null)
        {
            return null;
        }

        if (input.GetType().IsEnum)
        {
            return (int)input;
        }

        return input;
    }

    private class FakeDataCatalog : DataCatalog
    {
        private readonly ITestPersonBuilder _testPersonBuilder;

        public FakeDataCatalog(ITestPersonBuilder testPersonBuilder)
        {
            _testPersonBuilder = testPersonBuilder;
        }

        protected override ITestPersonBuilder CreateBuilder()
        {
            return _testPersonBuilder;
        }
    }
}
