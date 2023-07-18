using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IEksternKommunikationDefaultDataProvider
    {
        AbonnementV1Facade.CreateAbonnementRequestDtoWrapper GetDefaultDataForCreateAbonnementInAbonnementV1Facade();
        AbonnementV1Facade.CreateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForCreateAbonnerendeSystemInAbonnementV1Facade();
        AbonnementV1Facade.UpdateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForUpdateAbonnerendeSystemInAbonnementV1Facade();
        BeskedV1Facade.GenafsendWebservicebeskederRequestDtoWrapper GetDefaultDataForGenafsendWebservicebeskederInBeskedV1Facade();
        BeskedV1Facade.GetBeskederRequestDtoWrapper GetDefaultDataForGetBeskederInBeskedV1Facade();
        BeskedtypeV1Facade.CreateBeskedtypeRequestDtoWrapper GetDefaultDataForCreateBeskedtypeInBeskedtypeV1Facade();
        BeskedtypeV1Facade.CreateDistributionsstrategiRequestDtoWrapper GetDefaultDataForCreateDistributionsstrategiInBeskedtypeV1Facade();
        BeskedtypeV1Facade.CreateTilladtAbonnementRequestDtoWrapper GetDefaultDataForCreateTilladtAbonnementInBeskedtypeV1Facade();
        BeskedtypeV1Facade.CreateTilladtSystemAbonnementRequestDtoWrapper GetDefaultDataForCreateTilladtSystemAbonnementInBeskedtypeV1Facade();
        BeskedtypeV1Facade.DeleteDistributionsstrategiRequestDtoWrapper GetDefaultDataForDeleteDistributionsstrategiInBeskedtypeV1Facade();
        BeskedtypeV1Facade.DeleteTilladtAbonnementRequestDtoWrapper GetDefaultDataForDeleteTilladtAbonnementInBeskedtypeV1Facade();
        BeskedtypeV1Facade.DeleteTilladtSystemAbonnementRequestDtoWrapper GetDefaultDataForDeleteTilladtSystemAbonnementInBeskedtypeV1Facade();
        BeskedtypeV1Facade.UpdateBeskedtypeRequestDtoWrapper GetDefaultDataForUpdateBeskedtypeInBeskedtypeV1Facade();
        MessageV1Facade.GetAfsendteBeskederRequestDtoWrapper GetDefaultDataForGetMessageDistributionInMessageV1Facade();
    }
}
