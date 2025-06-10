using Star.Borgerkommunikation.CrossDomainTest;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic
{
    using Star.CrossDomainTest.WebApp2.DomainModel;
    using System;
    using System.Linq;

    public static class ReflectionActionBuilder
    {
        public static Action<IBorgerkommunikationTestPersonCreator> BuildAction(string methodId, BuilderMethodInput methodCall)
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