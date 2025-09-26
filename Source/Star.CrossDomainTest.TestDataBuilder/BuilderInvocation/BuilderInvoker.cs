using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.Reflection;
using TestPerson = Star.CrossDomainTest.Common.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal class BuilderInvoker : IBuilderInvoker
    {
        public event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
        public event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

        protected virtual void OnTestPersonCreatorStarted(TestPersonCreatorStartedEventArgs args) => TestPersonCreatorStarted?.Invoke(this, args);
        protected virtual void OnTestPersonCreatorCompleted(TestPersonCreatorCompletedEventArgs args) => TestPersonCreatorCompleted?.Invoke(this, args);

        public async Task<TestPerson> Invoke(IEnumerable<BuilderInstruction> builderInstructions, DateTime expiryDateTime, ISecurityContext securityContext, CancellationToken cancellationToken)
        {
            var environmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();
            IContainerEnvironment environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

            return await Invoke(builderInstructions, environment, expiryDateTime, securityContext, cancellationToken);
        }

        private async Task<TestPerson> Invoke(IEnumerable<BuilderInstruction> builderInstructions, IContainerEnvironment environment, DateTime expiryDateTime, ISecurityContext securityContext, CancellationToken cancellationToken)
        {
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
            builder.TestPersonCreatorStarted += (s, e) => OnTestPersonCreatorStarted(e);
            builder.TestPersonCreatorCompleted += (s, e) => OnTestPersonCreatorCompleted(e);

            foreach (BuilderInstruction builderInstruction in builderInstructions.Where(x => x.Application is null))
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == builderInstruction.MethodId);

                object?[] arguments = ArgumentBuilder.BuildArguments(builderInstruction.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }

            foreach (var builderInstruction in builderInstructions.Where(x => x.Application is not null))
            {
                switch (builderInstruction.Application)
                {
                    case StarApplication.Borgerindsats:
                        builder.InBorgerindsats(ReflectionActionBuilder.BuildAction<IBorgerindsatsTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.JobSearch:
                        builder.InJobSearch(ReflectionActionBuilder.BuildAction<IJobSearchTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.Borgerkommunikation:
                        builder.InBorgerkommunikation(ReflectionActionBuilder.BuildAction<IBorgerkommunikationTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.EksternKommunikation:
                        builder.InEksternKommunikation(ReflectionActionBuilder.BuildAction<IEksternKommunikationTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.EksterneData:
                        builder.InEksterneData(ReflectionActionBuilder.BuildAction<IEksterneDataTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.Kontaktforloeb:
                        builder.InKontaktforloeb(ReflectionActionBuilder.BuildAction<IKontaktforloebTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.VisiteringOgStatus:
                        builder.InVisiteringOgStatus(ReflectionActionBuilder.BuildAction<IVisiteringOgStatusTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.Match:
                        builder.InMatch(ReflectionActionBuilder.BuildAction<IMatchTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.Virksomhedsindsats:
                        builder.InVirksomhedsIndsats(ReflectionActionBuilder.BuildAction<IVirksomhedsIndsatsTestPersonCreator>(builderInstruction));
                        break;
                    case StarApplication.Ydelsesudstilling:
                        builder.InYdelsesudstilling(ReflectionActionBuilder.BuildAction<IYdelsesudstillingTestPersonCreator>(builderInstruction));
                        break;
                }
            }

            return await builder.Build(environment, securityContext, expiryDateTime, cancellationToken);
        }
    }
}