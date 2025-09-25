using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic;

internal class BuilderInstructionExtractor
{
    public static IEnumerable<BuilderInstruction> ExtractInstructions(IEnumerable<MethodInvocation> invocations)
    {
        List<BuilderInstruction> builderInstructions = new();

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

        return builderInstructions;
    }

    private static bool TryGetSubBuilderInvocations(MethodInvocation invocation, out IEnumerable<BuilderInstruction>? subBuilderMethodInvocations)
    {
        if (invocation.Arguments.Length == 1)
        {
            switch (invocation.Arguments[0])
            {
                case Action<IBorgerindsatsTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Borgerindsats);
                    return true;
                case Action<IJobSearchTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.JobSearch);
                    return true;
                case Action<IBorgerkommunikationTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Borgerkommunikation);
                    return true;
                case Action<IEksternKommunikationTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.EksternKommunikation);
                    return true;
                case Action<IEksterneDataTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.EksterneData);
                    return true;
                case Action<IKontaktforloebTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Kontaktforloeb);
                    return true;
                case Action<IVisiteringOgStatusTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.VisiteringOgStatus);
                    return true;
                case Action<IMatchTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Match);
                    return true;
                case Action<IVirksomhedsIndsatsTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Virksomhedsindsats);
                    return true;
                case Action<IYdelsesudstillingTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Ydelsesudstilling);
                    return true;
                case Action<IMedlemskabstilknytningTestPersonCreator> action:
                    subBuilderMethodInvocations = GetBuilderInstructions(action, StarApplication.Medlemskabstilknytning);
                    break;
            }
        }

        subBuilderMethodInvocations = null;
        return false;
    }

    private static IEnumerable<BuilderInstruction> GetBuilderInstructions<T>(Action<T> action, StarApplication starApplication) where T : class, ITestPersonCreator
    {
        var invocations = new List<MethodInvocation>();
        //var mock = new ProxyGenerator().CreateInterfaceProxyWithoutTarget<T>();
        var subBuilderMock = InvocationRecorder.Create<T>(null, invocations);
        action.Invoke(subBuilderMock);

        foreach (var subBuilderinvocation in invocations)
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
            Parameters = invocation.Arguments.Select((x, i) => new ParameterValue
            {
                Name = parameters[i].Name,
                Value = ValueConverter.ConvertToString(x),
            })
            .ToArray()
        };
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
