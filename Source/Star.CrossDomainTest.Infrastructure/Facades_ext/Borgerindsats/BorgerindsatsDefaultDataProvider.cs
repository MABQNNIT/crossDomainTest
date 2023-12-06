using Star.Borgerindsats.ClientApi.V2.Plan;
using Star.Borgerindsats.ClientApi.Shared;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    internal class BorgerindsatsDefaultDataProvider : IBorgerindsatsDefaultDataProvider
    {
        public AktivitetV1Facade.CreateAktivitetRequestDtoWrapper GetDefaultDataForCreateAktivitetInAktivitetV1Facade()
        {
            throw new NotImplementedException();
        }

        public IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper GetDefaultDataForAfslutKontraktInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper GetDefaultDataForCreateIntegrationslovsdataInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper GetDefaultDataForCreateKravTilJobsoegningInKravTilJobsoegningV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV1Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsforloebRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper GetDefaultDataForCreateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.UpdateRehabiliteringsindstillingRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }

        public AktivitetV1Facade.UpdateAktivitetRequestDtoWrapper GetDefaultDataForUpdateAktivitetInAktivitetV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.CreateAsylovergivelseRequestDtoWrapper GetDefaultDataForCreateAsylovergivelseInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.UpdateAsylovergivelseRequestDtoWrapper GetDefaultDataForUpdateAsylovergivelseInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV2Facade()
        {
            PlanV2Facade.CreatePlanRequestDtoWrapper wrapper = new PlanV2Facade.CreatePlanRequestDtoWrapper();
            MyndighedDto myndighed = new MyndighedDto("101", OrganisationTypeCodeList.AKasse);
            SagsbehandlerDto sagsbehandler = new SagsbehandlerDto("mock", "mock@gmail.com", "mock", "mock", "00000000", "11223344");
            AnsvarligMyndighedDto ansvarligMyndighed = new AnsvarligMyndighedDto(myndighed, sagsbehandler);
            CreateMaalDto maal = new CreateMaalDto(Guid.NewGuid(), "målbeskrivelse", "målkode", MaalKodeTypeCodeList.Disco, 1);
            CreatePlanmaalDto planmaal = new CreatePlanmaalDto(ansvarligMyndighed, new List<CreateMaalDto> { maal }, DateTime.Now, "mock");
            wrapper.PlanType = PlanTypeCodeList.Jobplan;
            wrapper.Planmaal = planmaal;
            return wrapper;
        }

        public PlanV2Facade.UpdateMaalbeskrivelseRequestDtoWrapper GetDefaultDataForUpdateMaalbeskrivelseInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.UpdatePlanbeskrivelseRequestDtoWrapper GetDefaultDataForUpdatePlanbeskrivelseInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForCreateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
