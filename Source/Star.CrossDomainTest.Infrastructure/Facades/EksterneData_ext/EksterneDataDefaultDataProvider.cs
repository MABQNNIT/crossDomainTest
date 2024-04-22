using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataDefaultDataProvider : IEksterneDataDefaultDataProvider
    {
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
