using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataDefaultDataProvider : IEksterneDataDefaultDataProvider
    {
        public JobcenterV1Facade.CreateSubJobcenterRequestDtoWrapper GetDefaultDataForCreateSubJobcenterInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerstamdataV1Facade.UpdateBorgerstamdataRequestDtoWrapper GetDefaultDataForUpdateBorgerstamdataInBorgerstamdataV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobcenterV1Facade.UpdateJobcenterOplysningerRequestDtoWrapper GetDefaultDataForUpdateJobcenterOplysningerInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobcenterV1Facade.UpdateVirksomhedscenterRequestDtoWrapper GetDefaultDataForUpdateVirksomhedscenterInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
