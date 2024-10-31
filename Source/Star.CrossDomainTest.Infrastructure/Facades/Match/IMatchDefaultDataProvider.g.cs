using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IMatchDefaultDataProvider
    {
        JobannonceKlassificeringV1Facade.JobAdClassificationDtoWrapper GetDefaultDataForCreateJobAdClassificationInJobannonceKlassificeringV1Facade();
        PersonJobAdV1Facade.CreateViewedJobAdDtoWrapper GetDefaultDataForCreateViewedJobAdInPersonJobAdV1Facade();
    }
}
