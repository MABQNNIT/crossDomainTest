using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class PersonBuilder : IPersonBuilder
    {
        private readonly IBuilderInvoker _builderInvoker;

        public PersonBuilder(IBuilderInvoker builderInvoker)
        {
            _builderInvoker = builderInvoker;
        }
        public async Task<TestPerson> Build(IEnumerable<BuilderActionModel> actions)
        {
            IContainerEnvironmentBuilder environment = EnvironmentLoader.GetEnvironment();
            IEnumerable<MethodCall> methodCalls = Map(actions);

            return await _builderInvoker.Invoke(methodCalls, environment);
        }

        private static IEnumerable<MethodCall> Map(IEnumerable<BuilderActionModel> actions)
        {
            return actions.Select(x => new MethodCall(x.Method.MethodName, x.Method.MethodId, x.Method.Arguments.Select(y => new ParameterNameAndValue(y.Name, y.Value)), Map(x.SubActions)));
        }
    }
}
