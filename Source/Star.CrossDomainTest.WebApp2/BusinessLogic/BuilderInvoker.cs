using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp2.DomainModel;
using Star.Foundation.Framework.Security;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic
{
    public class BuilderInvoker
    {
        public Task<Infrastructure.Helpers.TestUtils.TestPerson> Invoke(IEnumerable<BuilderMethodInput> methodsCalls, IContainerEnvironment environment)
        {
            return InvokeBuilder(methodsCalls.ToArray(), environment);
        }

        private Task<Infrastructure.Helpers.TestUtils.TestPerson> InvokeBuilder(IEnumerable<BuilderMethodInput> builderMethodInputs, IContainerEnvironment environment)
        {
            ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
            foreach (BuilderMethodInput builderMethodInput in builderMethodInputs.Where(x => x.Application is null))
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == builderMethodInput.MethodId);

                object?[] arguments = ArgumentBuilder.BuildArguments(builderMethodInput.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }

            foreach (BuilderMethodInput methodCall in builderMethodInputs.Where(x => x.Application == StarApplication.Borgerkommunikation))
            {
                Action<IBorgerkommunikationTestPersonCreator> action = ReflectionActionBuilder.BuildAction(methodCall.MethodId, methodCall);
                builder.InBorgerkommunikation(action);
            }

            return builder.Build(environment);
        }
    }
}