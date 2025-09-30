using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.AfholdtSamtale;
using Star.Kontaktforloeb.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades_ext.Kontaktforloeb
{
    internal class KontaktforloebDefaultDataProvider : IKontaktforloebDefaultDataProvider
    {
        public AfholdtSamtaleV1Facade.CreateAfholdtSamtaleRequestDtoWrapper GetDefaultDataForCreateAfholdtSamtaleInAfholdtSamtaleV1Facade()
        {
            AfholdtSamtaleV1Facade.CreateAfholdtSamtaleRequestDtoWrapper wrapper = new AfholdtSamtaleV1Facade.CreateAfholdtSamtaleRequestDtoWrapper();
            SagsbehandlerDto sagsbehandler = new SagsbehandlerDto("Doe", "123456789", "Jane", "Line");
            AnsvarligMyndighedDto ansvarligMyndighed = new AnsvarligMyndighedDto(sagsbehandler, "10100", "Jobcenter København", OrganisationTypeCodeList.JobCenter);
            List<MoededeltagerDto> deltagere = new();
            wrapper.AfholdtSamtaleIdentifier = Guid.NewGuid();
            wrapper.SamtaleType = SamtaleTypeCodeList.JobSamtale;
            wrapper.IndkaldelseId = null;
            wrapper.AfholdendeMyndighed = ansvarligMyndighed;
            wrapper.MoedeStarttidspunkt = DateTime.Today.AddDays(-5).AddHours(10);
            wrapper.Samtaleform = SamtaleformTypeCodeList.PersonligKontakt;
            wrapper.GaestendeMyndighedIndkaldt = false;
            wrapper.MoededeltagelseStatus = null;
            wrapper.Moededeltagere = deltagere;
            wrapper.Aftalebeskrivelse = "Min aftale";
            return wrapper;
        }

        public AfholdtSamtaleV1Facade.CreateMoededeltagerRequestDtoWrapper GetDefaultDataForCreateMoededeltagerInAfholdtSamtaleV1Facade()
        {
            throw new NotImplementedException();
        }

        public AfholdtSamtaleV1Facade.UpdateAfholdtSamtaleRequestDtoWrapper GetDefaultDataForUpdateAfholdtSamtaleInAfholdtSamtaleV1Facade()
        {
            throw new NotImplementedException();
        }

        public AfholdtSamtaleV1Facade.UpdateMoededeltagerRequestDtoWrapper GetDefaultDataForUpdateMoededeltagerInAfholdtSamtaleV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.CreateBookingRequestDtoWrapper GetDefaultDataForCreateBookingInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.CreateFejlmeldingRequestDtoWrapper GetDefaultDataForCreateFejlmeldingInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.CreateOmbookingRequestDtoWrapper GetDefaultDataForCreateOmbookingInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.DeleteIndkaldelseRequestDtoWrapper GetDefaultDataForDeleteIndkaldelseInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetBookingdetaljerRequestDtoWrapper GetDefaultDataForGetBookingdetaljerInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetBookingdetaljerForOmbookingRequestDtoWrapper GetDefaultDataForGetBookingdetaljerForOmbookingInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetOmbookingMoedetiderRequestDtoWrapper GetDefaultDataForGetOmbookingMoedetiderInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetSelvbookingMoedetiderRequestDtoWrapper GetDefaultDataForGetSelvbookingMoedetiderInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetSelvbookingMoedetilbudRequestDtoWrapper GetDefaultDataForGetSelvbookingMoedetilbudInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingV1Facade.GetStraksbookingMoedetiderRequestDtoWrapper GetDefaultDataForGetStraksbookingMoedetiderInBorgerBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingTestSetupV1Facade.CreateTestMoedeRequestDtoWrapper GetDefaultDataForCreateTestMoedeInBorgerBookingTestSetupV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerBookingTestSetupV1Facade.UpdateTestMoedeRequestDtoWrapper GetDefaultDataForUpdateTestMoedeInBorgerBookingTestSetupV1Facade()
        {
            throw new NotImplementedException();
        }

        public FristV1Facade.CreateFristRequestDtoWrapper GetDefaultDataForCreateFristInFristV1Facade()
        {
            throw new NotImplementedException();
        }

        public FristV1Facade.CreateFristRequestDtoWrapper GetDefaultDataForCreateFrist2InFristV1Facade()
        {
            throw new NotImplementedException();
        }

        public FristV1Facade.UpdateFristRequestDtoWrapper GetDefaultDataForUpdateFristInFristV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.CreateIndkaldelseRequestDtoWrapper GetDefaultDataForCreateIndkaldelseInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.CreateIndkaldelseRequestDtoWrapper GetDefaultDataForCreateIndkaldelse2InIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.CreateMyndighedsdeltagerRequestDtoWrapper GetDefaultDataForCreateMyndighedsdeltagerInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.GetIndkaldelseSoegningRequestDtoWrapper GetDefaultDataForGetSoegningInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.SaveDeltagelsesvalgRequestDtoWrapper GetDefaultDataForSaveDeltagelsesvalgInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.UpdateIndkaldelseRequestDtoWrapper GetDefaultDataForUpdateIndkaldelseInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV1Facade.UpdateMyndighedsdeltagerRequestDtoWrapper GetDefaultDataForUpdateMyndighedsdeltagerInIndkaldelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.CreateBookingRequestDtoWrapper GetDefaultDataForCreateBookingInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.CreateFejlmeldingRequestDtoWrapper GetDefaultDataForCreateFejlmeldingInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.CreateOmbookingRequestDtoWrapper GetDefaultDataForCreateOmbookingInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.DeleteBookingRequestDtoWrapper GetDefaultDataForDeleteBookingInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.GetOmbookingMoedetiderRequestDtoWrapper GetDefaultDataForGetOmbookingMoedetiderInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobnetBookingV1Facade.GetSelvbookingMoedetiderRequestDtoWrapper GetDefaultDataForGetSelvbookingMoedetiderInJobnetBookingV1Facade()
        {
            throw new NotImplementedException();
        }

        public IndkaldelseV2Facade.CreateAuthorityParticipantRequestDtoWrapper GetDefaultDataForCreateAuthorityParticipantInIndkaldelseV2Facade() => throw new NotImplementedException();

        public IndkaldelseV2Facade.CreateBookingRequestDtoWrapper GetDefaultDataForCreateBookingInIndkaldelseV2Facade() => throw new NotImplementedException();

        public IndkaldelseV2Facade.GetBookingSearchRequestDtoWrapper GetDefaultDataForGetBookingSearchInIndkaldelseV2Facade() => throw new NotImplementedException();

        public IndkaldelseV2Facade.SaveParticipationChoiceRequestDtoWrapper GetDefaultDataForSaveParticipationChoiceInIndkaldelseV2Facade() => throw new NotImplementedException();

        public IndkaldelseV2Facade.UpdateAuthorityParticipantRequestDtoWrapper GetDefaultDataForUpdateAuthorityParticipantInIndkaldelseV2Facade() => throw new NotImplementedException();

        public IndkaldelseV2Facade.UpdateBookingRequestDtoWrapper GetDefaultDataForUpdateBookingInIndkaldelseV2Facade() => throw new NotImplementedException();

        public Facades.Kontaktforloeb.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public Facades.Kontaktforloeb.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
