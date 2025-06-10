using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp2.DomainModel;
using Star.Foundation.Framework.Security;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

internal class PersonaProvider
{
    public IEnumerable<Persona> GetPersonas()
    {
        yield return GetPersona(x => x.GetDagpengeModtager());
        yield return GetPersona(x => x.GetKontanthjaelpsmodtager());
        //yield return GetPersona(x => x.GetKontanthjaelpsmodtagerIkkeVisiteret());
        //yield return GetPersona(x => x.GetKontanthjaelpsModtagerAktivitetsparat());
        yield return GetPersona(x => x.GetSygedagpengemodtagerFraLedighed());
        //yield return GetPersona(x => x.GetSygedagpengemodtagerFraBeskaeftigelse());
        //yield return GetPersona(x => x.GetRehabilitent());
        //yield return GetPersona(x => x.GetIntegrationsKontrakt());
        //yield return GetPersona(x => x.GetDagpengemodtagerMedForsoeg());
        yield return GetPersona(x => x.GetSelvforsoergende());
        yield return GetPersona(x => x.GetIndvandrereOmfattetAfIntroduktionsforloebet());
        yield return GetPersona(x => x.GetBeskaeftigede());
        yield return GetPersona(x => x.GetHjemrejseydelsesmodtager());
        yield return GetPersona(x => x.GetFleksJobAnsat());
        yield return GetPersona(x => x.GetFleksJobVisiteret());
        //yield return GetPersona(x => x.GetUddannelseshjaelpModtager());
        //yield return GetPersona(x => x.GetJobParatKontakthjaelpsmodtager());
        //yield return GetPersona(x => x.GetUdenYdelse());
        //yield return GetPersona(x => x.GetRevalidering());
        //yield return GetPersona(x => x.GetForRevalidering());
        //yield return GetPersona(x => x.GetOvergangsydelsesmodtager());
        yield break;
    }

    private static Persona GetPersona(Func<DataCatalog, ITestPersonBuilder> func)
    {
        IMockWithInvocations<ITestPersonBuilder> mock = FakeBuilerGenerator.Generate<ITestPersonBuilder>();

        func.Invoke(new FakeDataCatalog(mock.Instance));

        List<BuilderMethodInput> builderMethodInputs = new List<BuilderMethodInput>();

        List<MethodInvocation> invocations = mock.GetMethodInvocations();

        foreach (var invocation in invocations)
        {
            if (invocation.Arguments.Length == 1 && invocation.Arguments[0] is Action<Star.Borgerkommunikation.CrossDomainTest.IBorgerkommunikationTestPersonCreator> action1)
            {
                var subBuilderMock = FakeBuilerGenerator.Generate<Star.Borgerkommunikation.CrossDomainTest.IBorgerkommunikationTestPersonCreator>();
                action1.Invoke(subBuilderMock.Instance);

                var subBuilderInvocations = subBuilderMock.GetMethodInvocations();

                foreach (var subBuilderinvocation in subBuilderInvocations)
                {
                    builderMethodInputs.Add(GetBuilderMethodInput(subBuilderinvocation, StarApplication.Borgerkommunikation));
                }
            }
            else
            {
                builderMethodInputs.Add(GetBuilderMethodInput(invocation, null));
            }
        }

        return PersonaBuilder.BuildPersona(builderMethodInputs);
    }

    private static BuilderMethodInput GetBuilderMethodInput(MethodInvocation invocation, StarApplication? application)
    {
        var parameters = invocation.Method.GetParameters();

        return new BuilderMethodInput
        {
            MethodName = invocation.Method.Name,
            MethodId = invocation.Method.ToString().Hash(),
            Description = invocation.Method.GetCustomAttribute<DescriptionAttribute>()?.Description,
            Application = application,
            Parameters = invocation.Arguments.Select((x, i) => new ParameterValue
            {
                Name = parameters[i].Name,
                Type = parameters[i].ParameterType,
                Value = x,
                Required = parameters[i].IsNullable()
            })
            .ToArray()
        };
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
