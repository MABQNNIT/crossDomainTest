using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ReflectionActionBuilderV2
    {
        public static Action<T> BuildAction<T>(BuilderInstruction builderInstruction) where T : class
        {
            var method = typeof(T).GetInterfaces().SelectMany(x => x.GetMethods()).Single(x => x.ToString()!.Hash() == builderInstruction.MethodId);
            var parameters = ArgumentBuilderV2.BuildArguments(builderInstruction.Parameters.ToArray(), method.GetParameters());

            return builder =>
            {
                method.Invoke(builder, parameters);
            };
        }
    }
}