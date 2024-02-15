using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext;

public class EksterneDataTestContext : TestContextBase<EksterneDataImpersonatedTestContext, EksterneDataBatchJobFacade>
{
    protected override string GetConnectionString()
    {
        return Environment.EksterneData!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.EksterneData.GetEventReceiverContainers();

    public EksterneDataTestContext(TestContextArgs<EksterneDataBatchJobFacade> args)
        : base(args)
    {
    }

    protected override EksterneDataImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new EksterneDataImpersonatedTestContext(new EksterneDataFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    public Task ExecuteDbOperationInStagingAsync(Func<DbHelper, TestPerson, Task> func)
    {
        var dbHelper = new DbHelper(Environment.EksterneData.StagingDatabase.GetConnectionString(true));
        return func(dbHelper, TestPerson);
    }

    public static Task InsertCprChange(string oldCivilRegistrationIdentifier, string newCivilRegistrationIdentifier, DbHelper dbHelper)
    {
        return dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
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

    public static Task InsertBorgerstamdataOpdateretEventData(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName, DbHelper dbHelper, TestPerson person)
    {
        return dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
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

    public static Task InsertMunicipalityChange(int municipality, DbHelper dbHelper, TestPerson person)
    {
        return dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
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
            Bopaelskommunekode = municipality,
            Statsborgerskab = 5100,
            Indrejsedato = new DateTime(2023, 1, 1),
            //NavneOgAdressebeskyttelseStartdato = NULL,
            //NavneOgAdressebeskyttelseSlutdato = NULL,
            CONavn = "",
            Vejnavn = "Gærtorvet",
            Husnummer = "1",
            Etage = "1",
            SideDoer = "tv",
            Bygningsnummer = "1",
            Bynavn = "",
            Postnummer = "1799",
            Postdistrikt = "København",
            DarAdresse = Guid.NewGuid(),
            Breddegrad = 55.4276265,
            Laengdegrad = 10.43398674,
            Landekode = 5100,
            //Geokoordinat = "0xE6100000010C94331477BCB64B4033658E8233DE2440",
            Processed = 0,
            CreatedDateTime = DateTime.Now
        });
    }

    public static Task InsertCitizenBecommingDead(DbHelper dbHelper, TestPerson person)
    {
        return dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
        {
            PersonNummer = person.CivilRegistrationIdentifier,
            Personnummerhistorikstruktur = "[]",
            Personstatus = 90, // Død
            Personstatushaendelsesdato = new DateTime(1753, 01, 01),
            Fornavne = "Ananthajothy",
            Mellemnavn = "Cheikhou",
            Efternavn = "Padeleimon",
            Foedselsdato = new DateTime(1989, 02, 06),
            KoenId = 1,
            NordiskBorger = 1,
            CivilstandstypeId = 1,
            Bopaelskommunekode = int.Parse(person.JobCenter) / 100,
            Statsborgerskab = 5100,
            Indrejsedato = new DateTime(2023, 1, 1),
            //NavneOgAdressebeskyttelseStartdato = NULL,
            //NavneOgAdressebeskyttelseSlutdato = NULL,
            CONavn = "",
            Vejnavn = "Gærtorvet",
            Husnummer = "1",
            Etage = "1",
            SideDoer = "tv",
            Bygningsnummer = "1",
            Bynavn = "",
            Postnummer = "1799",
            Postdistrikt = "København",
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