using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.PersonaProviderLogic;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ReflectionActionBuilder
    {
        public static Action<T> BuildAction<T>(BuilderInstruction builderInstruction) where T : class
        {
            var method = typeof(T).GetInterfaces().SelectMany(x => x.GetMethods()).Single(x => x.ToString()!.Hash() == builderInstruction.MethodId);
            var parameters = ArgumentBuilder.BuildArguments(builderInstruction.Parameters.ToArray(), method.GetParameters());

            return builder =>
            {
                method.Invoke(builder, parameters);
            };
        }
    }
}