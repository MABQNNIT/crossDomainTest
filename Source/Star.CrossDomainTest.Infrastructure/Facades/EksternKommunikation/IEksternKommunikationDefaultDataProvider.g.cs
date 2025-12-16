using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IEksternKommunikationDefaultDataProvider
    {
        AbonnementV1Facade.CreateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForCreateAbonnerendeSystemInAbonnementV1Facade();
        AbonnementV1Facade.SyncAbonnementRequestDtoWrapper GetDefaultDataForSyncAbonnementerInAbonnementV1Facade();
        AbonnementV1Facade.UpdateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForUpdateAbonnerendeSystemInAbonnementV1Facade();
        AbonnementV2Facade.CreateSubscriberSystemRequestDtoWrapper GetDefaultDataForCreateSubscriberSystemInAbonnementV2Facade();
        AbonnementV2Facade.SyncSubscriptionRequestDtoWrapper GetDefaultDataForSyncSubscriptionsInAbonnementV2Facade();
        AbonnementV2Facade.UpdateSubscriberSystemRequestDtoWrapper GetDefaultDataForUpdateSubscriberSystemInAbonnementV2Facade();
        AbonnementV3Facade.CreateSubscriberSystemRequestDtoWrapper GetDefaultDataForCreateSubscriberSystemInAbonnementV3Facade();
        AbonnementV3Facade.SyncSubscriptionRequestDtoWrapper GetDefaultDataForSyncSubscriptionsInAbonnementV3Facade();
        AbonnementV3Facade.UpdateSubscriberSystemRequestDtoWrapper GetDefaultDataForUpdateSubscriberSystemInAbonnementV3Facade();
        BeskedV1Facade.GenafsendWebservicebeskederRequestDtoWrapper GetDefaultDataForGenafsendWebservicebeskederInBeskedV1Facade();
        BeskedV2Facade.ResendMessagesRequestDtoWrapper GetDefaultDataForResendMessagesInBeskedV2Facade();
        BeskedtypeV1Facade.CreateDistributionsstrategiRequestDtoWrapper GetDefaultDataForCreateDistributionsstrategiInBeskedtypeV1Facade();
        BeskedtypeV1Facade.DeleteDistributionsstrategiRequestDtoWrapper GetDefaultDataForDeleteDistributionsstrategiInBeskedtypeV1Facade();
        BeskedtypeV1Facade.UpdateBeskedtypeRequestDtoWrapper GetDefaultDataForUpdateBeskedtypeInBeskedtypeV1Facade();
        BeskedtypeV2Facade.CreateDistributionstrategyRequestDtoWrapper GetDefaultDataForCreateDistributionstrategyInBeskedtypeV2Facade();
        BeskedtypeV2Facade.DeleteDistributionstrategyRequestDtoWrapper GetDefaultDataForDeleteDistributionstrategyInBeskedtypeV2Facade();
        BeskedtypeV2Facade.UpdateMessagetypeRequestDtoWrapper GetDefaultDataForUpdateMessagetypeInBeskedtypeV2Facade();
        ContactInformationVerificationV1Facade.CreateVerificationCodeRequestDtoWrapper GetDefaultDataForCreateVerificationCodeInContactInformationVerificationV1Facade();
        DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade();
        DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade();
        ExternalCommunicationStatusV1Facade.NotificationStatusEmailRequestDtoWrapper GetDefaultDataForNotificationStatusEmailInExternalCommunicationStatusV1Facade();
        ExternalCommunicationStatusV1Facade.NotificationStatusSmsRequestDtoWrapper GetDefaultDataForNotificationStatusSmsInExternalCommunicationStatusV1Facade();
    }
}
