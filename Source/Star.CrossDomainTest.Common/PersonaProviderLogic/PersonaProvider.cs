using Star.CrossDomainTest.Common.BuilderInvocation;

namespace Star.CrossDomainTest.Common.PersonaProviderLogic;

internal class PersonaProvider : IPersonaProvider
{
    public IEnumerable<BuilderInstruction> GetPersonaInstructions(Func<DataCatalog, ICrossDomainTestPersonBuilder> func)
    {
        List<MethodInvocation> invocations = new();
        var mock = InvocationRecorder.Create<ICrossDomainTestPersonBuilder>(null, invocations);

        func.Invoke(new FakeDataCatalog(mock));

        return BuilderInstructionExtractor.ExtractInstructions(invocations);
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
