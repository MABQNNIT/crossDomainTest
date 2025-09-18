using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Audit;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.TestDataBuilder.Audit;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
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
        private readonly IAuditLogger _auditLogger;
        public event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
        public event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

        public BuilderInvoker(IAuditLogger auditLogger)
        {
            _auditLogger = auditLogger;
        }

        protected virtual void OnTestPersonCreatorStarted(TestPersonCreatorStartedEventArgs args) => TestPersonCreatorStarted?.Invoke(this, args);
        protected virtual void OnTestPersonCreatorCompleted(TestPersonCreatorCompletedEventArgs args) => TestPersonCreatorCompleted?.Invoke(this, args);


        public async Task<TestPerson> Invoke(IEnumerable<BuilderMethodInvocation> methodsCalls, IContainerEnvironment environment, CancellationToken cancellationToken)
        {
            _auditLogger.Audit(TestdatabuilderStarted.Instance, new AuditMessage<string>(null, "No context"));
            var testPerson = await InvokeBuilder(methodsCalls.ToArray(), environment, cancellationToken);
            _auditLogger.Audit(TestdatabuilderComplete.Instance, new AuditMessage<string>(testPerson.CivilRegistrationIdentifier, "Success"));
            return testPerson;
        }

        private Task<TestPerson> InvokeBuilder(ICollection<BuilderMethodInvocation> builderMethodInputs, IContainerEnvironment environment, CancellationToken cancellationToken)
        {
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
            builder.TestPersonCreatorStarted += (s, e) => OnTestPersonCreatorStarted(e);
            builder.TestPersonCreatorCompleted += (s, e) => OnTestPersonCreatorCompleted(e);

            foreach (BuilderMethodInvocation builderMethodInput in builderMethodInputs.Where(x => x.Application is null))
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == builderMethodInput.MethodId);

                object?[] arguments = ArgumentBuilder.BuildArguments(builderMethodInput.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }

            foreach (BuilderMethodInvocation methodCall in builderMethodInputs.Where(x => x.Application is not null))
            {
                switch (methodCall.Application)
                {
                    case StarApplication.Borgerindsats:
                        builder.InBorgerindsats(ReflectionActionBuilder.BuildAction<IBorgerindsatsTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.JobSearch:
                        builder.InJobSearch(ReflectionActionBuilder.BuildAction<IJobSearchTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.Borgerkommunikation:
                        builder.InBorgerkommunikation(ReflectionActionBuilder.BuildAction<IBorgerkommunikationTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.EksternKommunikation:
                        builder.InEksternKommunikation(ReflectionActionBuilder.BuildAction<IEksternKommunikationTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.EksterneData:
                        builder.InEksterneData(ReflectionActionBuilder.BuildAction<IEksterneDataTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.Kontaktforloeb:
                        builder.InKontaktforloeb(ReflectionActionBuilder.BuildAction<IKontaktforloebTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.VisiteringOgStatus:
                        builder.InVisiteringOgStatus(ReflectionActionBuilder.BuildAction<IVisiteringOgStatusTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.Match:
                        builder.InMatch(ReflectionActionBuilder.BuildAction<IMatchTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.Virksomhedsindsats:
                        builder.InVirksomhedsIndsats(ReflectionActionBuilder.BuildAction<IVirksomhedsIndsatsTestPersonCreator>(methodCall));
                        break;
                    case StarApplication.Ydelsesudstilling:
                        builder.InYdelsesudstilling(ReflectionActionBuilder.BuildAction<IYdelsesudstillingTestPersonCreator>(methodCall));
                        break;
                }
            }

            return builder.Build(environment, cancellationToken);
        }
    }
}