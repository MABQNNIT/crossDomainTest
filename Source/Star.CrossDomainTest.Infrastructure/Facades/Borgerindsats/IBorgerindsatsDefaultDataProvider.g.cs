using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IBorgerindsatsDefaultDataProvider
    {
        AktivitetV1Facade.CreateAktivitetRequestDtoWrapper GetDefaultDataForCreateAktivitetInAktivitetV1Facade();
        AsylovergivelseV1Facade.CreateAsylOvergivelseRequestDtoWrapper GetDefaultDataForCreateAsylOvergivelseInAsylovergivelseV1Facade();
        AsylovergivelseV1Facade.UpdateAsylOvergivelseRequestDtoWrapper GetDefaultDataForUpdateAsylOvergivelseInAsylovergivelseV1Facade();
        IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper GetDefaultDataForAfslutKontraktInIntegrationslovV1Facade();
        IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper GetDefaultDataForCreateIntegrationslovsdataInIntegrationslovV1Facade();
        KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper GetDefaultDataForCreateKravTilJobsoegningInKravTilJobsoegningV1Facade();
        PlanV1Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV1Facade();
        RehabiliteringsforloebV1Facade.UpdateRehabiliteringsforloebRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade();
        RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper GetDefaultDataForCreateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade();
        RehabiliteringsindstillingV1Facade.UpdateRehabiliteringsindstillingRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade();
    }
}
