using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.Foundation.Framework.Security;
using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal class BuilderInvoker : IBuilderInvoker
    {
        public Task<Infrastructure.Helpers.TestUtils.TestPerson> Invoke(IEnumerable<BuilderMethodInvocation> methodsCalls, IContainerEnvironment environment)
        {
            return InvokeBuilder(methodsCalls.ToArray(), environment);
        }

        private Task<Infrastructure.Helpers.TestUtils.TestPerson> InvokeBuilder(IEnumerable<BuilderMethodInvocation> builderMethodInputs, IContainerEnvironment environment)
        {
            ITestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
            foreach (BuilderMethodInvocation builderMethodInput in builderMethodInputs.Where(x => x.Application is null))
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == builderMethodInput.MethodId);

                object?[] arguments = ArgumentBuilder.BuildArguments(builderMethodInput.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }

            foreach (BuilderMethodInvocation methodCall in builderMethodInputs.Where(x => x.Application == StarApplication.Borgerkommunikation))
            {
                Action<IBorgerkommunikationTestPersonCreator> action = ReflectionActionBuilder.BuildAction(methodCall.MethodId, methodCall);
                builder.InBorgerkommunikation(action);
            }

            return builder.Build(environment);
        }
    }
}