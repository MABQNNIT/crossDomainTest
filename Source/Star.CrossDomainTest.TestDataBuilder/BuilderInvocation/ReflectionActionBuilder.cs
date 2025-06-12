using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ReflectionActionBuilder
    {
        public static Action<T> BuildAction<T>(BuilderMethodInvocation methodCall) where T : class
        {
            var method = typeof(T).GetInterfaces().SelectMany(x => x.GetMethods()).Single(x => x.ToString()!.Hash() == methodCall.MethodId);
            var parameters = ArgumentBuilder.BuildArguments(methodCall.Parameters.ToArray(), method.GetParameters());

            return builder =>
            {
                method.Invoke(builder, parameters);
            };
        }
    }
}