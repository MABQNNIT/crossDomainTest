using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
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

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal class PersonaProviderV2 : IPersonaProviderV2
{
    public PersonaV2 GetPersona(Func<DataCatalog, ICrossDomainTestPersonBuilder> func)
    {
        IMockWithInvocations<ICrossDomainTestPersonBuilder> mock = FakeBuilderGenerator.Generate<ICrossDomainTestPersonBuilder>();

        func.Invoke(new FakeDataCatalog(mock.Instance));

        List<BuilderInstruction> builderInstructions = new();

        List<MethodInvocation> invocations = mock.GetMethodInvocations();

        foreach (var invocation in invocations)
        {
            if (TryGetSubBuilderInvocations(invocation, out var subBuilderMethodInvocations))
            {
                builderInstructions.AddRange(subBuilderMethodInvocations!);
            }
            else
            {
                builderInstructions.Add(GetBuilderMethodInvocation(invocation, null));
            }
        }

        return PersonaBuilderV2.BuildPersona(builderInstructions);
    }

    private static bool TryGetSubBuilderInvocations(MethodInvocation invocation, out IEnumerable<BuilderInstruction>? subBuilderMethodInvocations)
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


    private static IEnumerable<BuilderInstruction> GetBuilderMethodInvocations<T>(Action<T> action1, StarApplication starApplication) where T : class
    {
        var subBuilderMock = FakeBuilderGenerator.Generate<T>();
        action1.Invoke(subBuilderMock.Instance);

        var subBuilderInvocations = subBuilderMock.GetMethodInvocations();

        foreach (var subBuilderinvocation in subBuilderInvocations)
        {
            yield return GetBuilderMethodInvocation(subBuilderinvocation, starApplication);
        }
    }

    private static BuilderInstruction GetBuilderMethodInvocation(MethodInvocation invocation, StarApplication? application)
    {
        var parameters = invocation.Method.GetParameters();

        return new BuilderInstruction
        {
            MethodName = invocation.Method.Name,
            MethodId = invocation.Method.ToString().Hash(),
            Application = application,
            Parameters = invocation.Arguments.Select((x, i) => new Parameter
            {
                Name = parameters[i].Name,
                Value = GetValue(x),
            })
            .ToArray()
        };
    }

    private static string? GetValue(object? input)
    {
        if (input is null)
        {
            return null;
        }

        return input.ToString();
    }

    private class FakeDataCatalog : DataCatalog
    {
        private readonly ICrossDomainTestPersonBuilder _testPersonBuilder;

        public FakeDataCatalog(ICrossDomainTestPersonBuilder testPersonBuilder)
        {
            _testPersonBuilder = testPersonBuilder;
        }

        protected override ICrossDomainTestPersonBuilder CreateBuilder()
        {
            return _testPersonBuilder;
        }
    }
}
