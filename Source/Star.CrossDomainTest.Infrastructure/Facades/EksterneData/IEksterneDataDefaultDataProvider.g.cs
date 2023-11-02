using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IEksterneDataDefaultDataProvider
    {
        EmploymentV1Facade.CreateEmploymentRequestDtoWrapper GetDefaultDataForCreateEmploymentInEmploymentV1Facade();
        EmploymentV1Facade.UpdateEmploymentRequestDtoWrapper GetDefaultDataForUpdateEmploymentInEmploymentV1Facade();
        JobcenterV1Facade.UpdateJobcenterOplysningerRequestDtoWrapper GetDefaultDataForUpdateJobcenterOplysningerInJobcenterV1Facade();
        JobcenterV1Facade.UpdateVirksomhedscenterRequestDtoWrapper GetDefaultDataForUpdateVirksomhedscenterInJobcenterV1Facade();
    }
}
