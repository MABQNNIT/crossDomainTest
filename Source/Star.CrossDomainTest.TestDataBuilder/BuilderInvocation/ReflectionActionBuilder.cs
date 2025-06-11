using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ReflectionActionBuilder
    {
        public static Action<IBorgerkommunikationTestPersonCreator> BuildAction(string methodId, BuilderMethodInvocation methodCall)
        {
            var type = typeof(IBorgerkommunikationTestPersonCreator).GetInterfaces().Last();

            var method = type
                .GetMethods()
                .Single(x => x.ToString()!.Hash() == methodId);

            var parameters = ArgumentBuilder.BuildArguments(methodCall.Parameters.ToArray(), method.GetParameters());

            return (builder) =>
            {
                method.Invoke(builder, parameters);
            };
        }
    }
}