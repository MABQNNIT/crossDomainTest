using Star.Borgerkommunikation.CodeLists;
using Star.Ydelsesudstilling.ClientApi.V1.Dagpenge;
using Star.Ydelsesudstilling.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext
{
    internal class YdelsesudstillingDefaultDataProvider : IYdelsesudstillingDefaultDataProvider
    {
        public BenefitsAccountV1Facade.UpdateShorteningReportDtoWrapper GetDefaultDataForUpdateShorteningReportInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public DagpengeV1Facade.CreateDagpengeRequestDtoWrapper GetDefaultDataForCreateDagpengeInDagpengeV1Facade()
        {
            DagpengeV1Facade.CreateDagpengeRequestDtoWrapper wrapper = new();

            wrapper.DagpengeId = Guid.NewGuid();

            wrapper.Udbetalingsmaaned = "2024-02";
            wrapper.Forsikringsgrad = InsuranceCategoryTypeCodeList.Fuldtidsforsikret;
            wrapper.UdbetalteTimerPrimoSats = 120;
            wrapper.UdbetalteTimerUltimoSats = 130;
            wrapper.UltimoMaanedssats = 14000;
            wrapper.ForbrugteDagpengetimer = 10;
            wrapper.Karantaenetimer = 11;
            wrapper.TimerFrivilligtUloennetArbejde = 5;
            wrapper.FradragForUdbetaltElevloen = 3000;
            TimebelaegningDto timebelaegningDto = new TimebelaegningDto(DagpengebelaegningTypeCodeList.BelaegningIndtaegter, 10);
            IList<TimebelaegningDto> timebelaegningssamling = new List<TimebelaegningDto>() { timebelaegningDto };
            wrapper.DageMedBelaegning = new List<DagMedBelaegningDto>() { new DagMedBelaegningDto(new DateTime(2024, 2, 12), timebelaegningssamling) };
            wrapper.PrimoMaanedssats = 4000;

            return wrapper;
        }

        public DagpengeV1Facade.CreateUgerMedSupplerendeDagpengeRequestDtoWrapper GetDefaultDataForCreateUgerMedSupplerendeDagpengeInDagpengeV1Facade()
        {
            throw new NotImplementedException();
        }

        public EarlyPensionV1Facade.CreateEarlyPensionRequestDtoWrapper GetDefaultDataForCreateEarlyPensionInEarlyPensionV1Facade()
        {
            throw new NotImplementedException();
        }

        public EfterloensretV1Facade.CreateEfterloensretRequestDtoWrapper GetDefaultDataForCreateEfterloensretInEfterloensretV1Facade()
        {
            throw new NotImplementedException();
        }

        public EfterloensudbetalingV1Facade.CreateEfterloensudbetalingRequestDtoWrapper GetDefaultDataForCreateEfterloensudbetalingInEfterloensudbetalingV1Facade()
        {
            throw new NotImplementedException();
        }

        public EOESDagpengeV1Facade.CreateEOESDagpengeperiodeRequestDtoWrapper GetDefaultDataForCreateEOESDagpengeperiodeInEOESDagpengeV1Facade()
        {
            throw new NotImplementedException();
        }

        public EOESDagpengeV1Facade.UpdateEOESDagpengeperiodeRequestDtoWrapper GetDefaultDataForUpdateEOESDagpengeperiodeInEOESDagpengeV1Facade()
        {
            throw new NotImplementedException();
        }

        public FeriedagpengeV1Facade.CreateFeriedagpengeperiodeRequestDtoWrapper GetDefaultDataForCreateFeriedagpengeperiodeInFeriedagpengeV1Facade()
        {
            FeriedagpengeV1Facade.CreateFeriedagpengeperiodeRequestDtoWrapper wrapper = new();
            var today = DateTime.Today;
            var startDato = today.AddDays(10);
            var slutDato = today.AddDays(15);
            wrapper.Ferieafholdelsesaar = slutDato.Year;
            wrapper.Feriedagpengesats = 100.12;
            wrapper.Startdato = startDato;
            wrapper.Slutdato = slutDato;
            wrapper.FeriedagpengeId = Guid.NewGuid();
            wrapper.Feriedagpengedage = 5.0;

            return wrapper;
        }

        public BenefitsAccountV1Facade.CreateBenefitsAccountRequestDtoWrapper GetDefaultDataForCreateBenefitsAccountInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public BenefitsAccountV1Facade.UpdateBenefitsAccountRequestDtoWrapper GetDefaultDataForUpdateBenefitsAccountInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public BenefitsAccountV1Facade.UpdateBenefitsRateDtoWrapper GetDefaultDataForUpdateBenefitsRateInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public BenefitsAccountV1Facade.UpdateCounterDisplayDtoWrapper GetDefaultDataForUpdateCounterDisplayInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public BenefitsAccountV1Facade.UpdateQualifyingHoursReportDtoWrapper GetDefaultDataForUpdateQualifyingHoursReportInBenefitsAccountV1Facade()
        {
            throw new NotImplementedException();
        }

        public Ydelsesudstilling.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public Ydelsesudstilling.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
