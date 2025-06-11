using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.Foundation.Framework.Security;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal class PersonaProvider : IPersonaProvider
{
    public Persona GetPersona(Func<DataCatalog, ITestPersonBuilder> func)
    {
        IMockWithInvocations<ITestPersonBuilder> mock = FakeBuilderGenerator.Generate<ITestPersonBuilder>();

        func.Invoke(new FakeDataCatalog(mock.Instance));

        List<BuilderMethodInvocation> builderMethodInputs = new List<BuilderMethodInvocation>();

        List<MethodInvocation> invocations = mock.GetMethodInvocations();

        foreach (var invocation in invocations)
        {
            if (invocation.Arguments.Length == 1)
            {
                switch (invocation.Arguments[0])
                {
                    case Action<Borgerindsats.CrossDomainTest.IBorgerindsatsTestPersonCreator> action3:
                        break;


                }
            }

            if (invocation.Arguments.Length == 1 && invocation.Arguments[0] is Action<Borgerkommunikation.CrossDomainTest.IBorgerkommunikationTestPersonCreator> action1)
            {
                var subBuilderMock = FakeBuilderGenerator.Generate<Borgerkommunikation.CrossDomainTest.IBorgerkommunikationTestPersonCreator>();
                action1.Invoke(subBuilderMock.Instance);

                var subBuilderInvocations = subBuilderMock.GetMethodInvocations();

                foreach (var subBuilderinvocation in subBuilderInvocations)
                {
                    builderMethodInputs.Add(GetBuilderMethodInput(subBuilderinvocation, StarApplication.Borgerkommunikation));
                }
            }
            if (invocation.Arguments.Length == 1 && invocation.Arguments[0] is Action<Borgerindsats.CrossDomainTest.IBorgerindsatsTestPersonCreator> action2)
            {
                var subBuilderMock = FakeBuilderGenerator.Generate<Borgerindsats.CrossDomainTest.IBorgerindsatsTestPersonCreator>();
                action2.Invoke(subBuilderMock.Instance);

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

    private static BuilderMethodInvocation GetBuilderMethodInput(MethodInvocation invocation, StarApplication? application)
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
