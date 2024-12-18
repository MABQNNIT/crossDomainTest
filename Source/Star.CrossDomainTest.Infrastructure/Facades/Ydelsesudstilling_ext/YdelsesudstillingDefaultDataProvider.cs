namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext
{
    internal class YdelsesudstillingDefaultDataProvider : IYdelsesudstillingDefaultDataProvider
    {
        public DagpengeV1Facade.CreateDagpengeRequestDtoWrapper GetDefaultDataForCreateDagpengeInDagpengeV1Facade()
        {
            throw new NotImplementedException();
        }

        public DagpengeV1Facade.CreateUgerMedSupplerendeDagpengeRequestDtoWrapper GetDefaultDataForCreateUgerMedSupplerendeDagpengeInDagpengeV1Facade()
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
    }
}
