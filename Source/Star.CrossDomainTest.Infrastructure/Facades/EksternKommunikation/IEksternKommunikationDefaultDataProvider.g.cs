using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    public class EksternKommunikationDefaultDataProvider : IEksternKommunikationDefaultDataProvider
    {
        public AbonnementV1Facade.CreateAbonnementRequestDtoWrapper GetDefaultDataForCreateAbonnementInAbonnementV1Facade()
        {
            throw new NotImplementedException();
        }

        public AbonnementV1Facade.CreateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForCreateAbonnerendeSystemInAbonnementV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.CreateBeskedtypeRequestDtoWrapper GetDefaultDataForCreateBeskedtypeInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.CreateDistributionsstrategiRequestDtoWrapper GetDefaultDataForCreateDistributionsstrategiInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.CreateTilladtAbonnementRequestDtoWrapper GetDefaultDataForCreateTilladtAbonnementInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.CreateTilladtSystemAbonnementRequestDtoWrapper GetDefaultDataForCreateTilladtSystemAbonnementInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.DeleteDistributionsstrategiRequestDtoWrapper GetDefaultDataForDeleteDistributionsstrategiInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.DeleteTilladtAbonnementRequestDtoWrapper GetDefaultDataForDeleteTilladtAbonnementInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.DeleteTilladtSystemAbonnementRequestDtoWrapper GetDefaultDataForDeleteTilladtSystemAbonnementInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedV1Facade.GetBeskederRequestDtoWrapper GetDefaultDataForGetBeskederInBeskedV1Facade()
        {
            throw new NotImplementedException();
        }

        public MessageV1Facade.GetAfsendteBeskederRequestDtoWrapper GetDefaultDataForGetMessageDistributionInMessageV1Facade()
        {
            throw new NotImplementedException();
        }

        public AbonnementV1Facade.UpdateAbonnementRequestDtoWrapper GetDefaultDataForUpdateAbonnementInAbonnementV1Facade()
        {
            throw new NotImplementedException();
        }

        public AbonnementV1Facade.UpdateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForUpdateAbonnerendeSystemInAbonnementV1Facade()
        {
            throw new NotImplementedException();
        }

        public BeskedtypeV1Facade.UpdateBeskedtypeRequestDtoWrapper GetDefaultDataForUpdateBeskedtypeInBeskedtypeV1Facade()
        {
            throw new NotImplementedException();
        }
    }

    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IEksternKommunikationDefaultDataProvider
    {
        AbonnementV1Facade.CreateAbonnementRequestDtoWrapper GetDefaultDataForCreateAbonnementInAbonnementV1Facade();
        AbonnementV1Facade.CreateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForCreateAbonnerendeSystemInAbonnementV1Facade();
        AbonnementV1Facade.UpdateAbonnementRequestDtoWrapper GetDefaultDataForUpdateAbonnementInAbonnementV1Facade();
        AbonnementV1Facade.UpdateAbonnerendeSystemRequestDtoWrapper GetDefaultDataForUpdateAbonnerendeSystemInAbonnementV1Facade();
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
