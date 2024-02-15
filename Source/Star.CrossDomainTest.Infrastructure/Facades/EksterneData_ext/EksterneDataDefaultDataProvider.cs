using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using EmploymentV1Facade = Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EmploymentV1Facade;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataDefaultDataProvider : IEksterneDataDefaultDataProvider
    {
        public EmploymentV1Facade.CreateEmploymentRequestDtoWrapper GetDefaultDataForCreateEmploymentInEmploymentV1Facade()
        {
            throw new NotImplementedException();
        }

        public EmploymentV1Facade.UpdateEmploymentRequestDtoWrapper GetDefaultDataForUpdateEmploymentInEmploymentV1Facade()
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
