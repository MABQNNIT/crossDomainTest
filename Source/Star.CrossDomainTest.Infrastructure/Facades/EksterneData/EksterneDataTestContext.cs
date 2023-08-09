using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

public class EksterneDataTestContext : TestContextBase<EksterneDataImpersonatedTestContext, EksterneDataBatchJobFacade>
{
    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.EksterneData!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Enumerable.Empty<EventReceiverContainer?>();

    public EksterneDataTestContext(TestPerson testPerson, EksterneDataBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder) 
        : base(testPerson, StarApplication.EksterneData, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override EksterneDataImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new EksterneDataImpersonatedTestContext(new EksterneDataFacades(testPerson, securityContext, serviceProvider));
    }

    public static async Task InsertCprChange(string oldCivilRegistrationIdentifier, string newCivilRegistrationIdentifier, DbHelper dbHelper)
    {
        await dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
        {
            PersonNummer = newCivilRegistrationIdentifier,
            Personnummerhistorikstruktur = $"[{{\"Personnummer\":\"{oldCivilRegistrationIdentifier}\", \"Personstatus\":60, \"PersonnummerSlutdato\":\"1999-05-27T09:55:00+02:00\"}},{{\"Personnummer\":\"{newCivilRegistrationIdentifier}\", \"Personstatus\":1, \"PersonnummerSlutdato\":null}}]",
            Personstatus = 1,
            Personstatushaendelsesdato = new DateTime(1753, 01, 01),
            Fornavne = "Ananthajothy",
            Mellemnavn = "Cheikhou",
            Efternavn = "Padeleimon",
            Foedselsdato = new DateTime(1989, 02, 06),
            KoenId = 1,
            NordiskBorger = 1,
            CivilstandstypeId = 1,
            Bopaelskommunekode = 461,
            Statsborgerskab = 5100,
            Indrejsedato = new DateTime(2023, 1, 1),
            //NavneOgAdressebeskyttelseStartdato = NULL,
            //NavneOgAdressebeskyttelseSlutdato = NULL,
            CONavn = "",
            Vejnavn = "Noget",
            Husnummer = "1",
            Etage = "1",
            SideDoer = "tv",
            Bygningsnummer = "",
            Bynavn = "København",
            Postnummer = "2000",
            Postdistrikt = "Hundested",
            DarAdresse = Guid.NewGuid(),
            Breddegrad = 55.4276265,
            Laengdegrad = 10.43398674,
            Landekode = 5100,
            //Geokoordinat = "0xE6100000010C94331477BCB64B4033658E8233DE2440",
            Processed = 0,
            CreatedDateTime = DateTime.Now
        });
    }

    public static async Task InsertBorgerstamdataOpdateretEventData(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName, DbHelper dbHelper, TestPerson person)
    {
        await dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
        {
            PersonNummer = person.CivilRegistrationIdentifier,
            Personnummerhistorikstruktur = "[]",
            Personstatus = 1,
            Personstatushaendelsesdato = new DateTime(1753, 01, 01),
            Fornavne = "Ananthajothy",
            Mellemnavn = "Cheikhou",
            Efternavn = "Padeleimon",
            Foedselsdato = new DateTime(1989, 02, 06),
            KoenId = 1,
            NordiskBorger = 1,
            CivilstandstypeId = 1,
            Bopaelskommunekode = 461,
            Statsborgerskab = 5100,
            Indrejsedato = new DateTime(2023, 1, 1),
            //NavneOgAdressebeskyttelseStartdato = NULL,
            //NavneOgAdressebeskyttelseSlutdato = NULL,
            CONavn = "",
            Vejnavn = streetName,
            Husnummer = streetBuildingIdentifier,
            Etage = "1",
            SideDoer = "tv",
            Bygningsnummer = streetBuildingIdentifier,
            Bynavn = "",
            Postnummer = postCodeIdentifier,
            Postdistrikt = districtName,
            DarAdresse = Guid.NewGuid(),
            Breddegrad = 55.4276265,
            Laengdegrad = 10.43398674,
            Landekode = 5100,
            //Geokoordinat = "0xE6100000010C94331477BCB64B4033658E8233DE2440",
            Processed = 0,
            CreatedDateTime = DateTime.Now
        });
    }
}