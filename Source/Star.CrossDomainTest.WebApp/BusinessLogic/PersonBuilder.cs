using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class PersonBuilder
    {

        public static async Task<TestPerson> Build(IEnumerable<BuilderActionModel> actions)
        {
            IContainerEnvironmentBuilder environment = EnvironmentLoader.GetEnvironment();
            IEnumerable<MethodCall> methodCalls = Map(actions);

            return await new BuilderInvoker().Invoke(methodCalls, environment);
        }

        private static IEnumerable<MethodCall> Map(IEnumerable<BuilderActionModel> actions)
        {
            return actions.Select(x => new MethodCall(x.Method.MethodName, x.Method.MethodId, x.Method.Arguments.Select(y => new ParameterNameAndValue(y.Name, y.Value)), Map(x.SubActions)));
        }
    }
}
