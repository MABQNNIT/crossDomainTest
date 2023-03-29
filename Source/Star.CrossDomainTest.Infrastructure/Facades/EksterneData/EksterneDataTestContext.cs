using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    public class EksterneDataTestContext : TestContextBase<EksterneDataImpersonatedTestContext, EksterneDataBatchJobFacade>
    {
        private readonly ITestPerson _testPerson;

        public EksterneDataTestContext(ITestPerson testPerson, EksterneDataBatchJobFacade batchJobFacade, IServiceProvider serviceProvider) : base(testPerson, StarApplication.EksterneData, batchJobFacade, serviceProvider)
        {
            _testPerson = testPerson;
        }

        protected override EksterneDataImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            return new EksterneDataImpersonatedTestContext(new EksterneDataFacades(testPerson, securityContext, serviceProvider));
        }

        public async Task InsertCprChange(string newCpr)
        {
            var dbHelper = new DbHelper(Constants.GetStagingDwhConnectionString(true));

            //dbHelper.ExecuteNonQuery(@"insert into [Event].[AdresseOpdateretEvent_v1] select @p0, '[{""CONavn"":"""",""Vejnavn"":""Poppelvej"",""Husnummer"":""27"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":null,""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2002-07-29T00:00:00.0+01:00"",""Slutdato"":""2020-04-01T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.99141965,""Laengdegrad"":12.01186477}},{""CONavn"":"""",""Vejnavn"":""H N Andersensvej"",""Husnummer"":""117"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":""0A3F50A9-F91F-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2020-04-01T00:00:00.0+01:00"",""Slutdato"":""2021-01-01T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.96325195,""Laengdegrad"":11.86334321}},{""CONavn"":"""",""Vejnavn"":""Birkemosevej"",""Husnummer"":""9E"",""Etage"":""1"",""SideDoer"":""th"",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3400"",""Postdistrikt"":""Hillerød"",""DarAdresse"":""0A3F50A9-D2B9-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2021-01-01T00:00:00.0+01:00"",""Slutdato"":""2021-10-31T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.93716282,""Laengdegrad"":12.31088292}},{""CONavn"":"""",""Vejnavn"":""H N Andersensvej"",""Husnummer"":""117"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":""0A3F50A9-F91F-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2021-10-31T00:00:00.0+01:00"",""Slutdato"":null,""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.96325195,""Laengdegrad"":11.86334321}}]', 0, getdate()", _testPerson.CivilRegistrationIdentifier);
            await dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
            {
                PersonNummer = _testPerson.CivilRegistrationIdentifier,
                Personnummerhistorikstruktur = $"[{{\"Personnummer\":\"{_testPerson.CivilRegistrationIdentifier}\", \"Personstatus\":60, \"PersonnummerSlutdato\":\"1999-05-27T09:55:00+02:00\"}},{{\"Personnummer\":\"{newCpr}\", \"Personstatus\":1, \"PersonnummerSlutdato\":null}}]",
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


        public async Task InsertAddresseOpdateretEventData(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
        {
            var dbHelper = new DbHelper(Constants.GetStagingDwhConnectionString(true));

            //dbHelper.ExecuteNonQuery(@"insert into [Event].[AdresseOpdateretEvent_v1] select @p0, '[{""CONavn"":"""",""Vejnavn"":""Poppelvej"",""Husnummer"":""27"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":null,""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2002-07-29T00:00:00.0+01:00"",""Slutdato"":""2020-04-01T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.99141965,""Laengdegrad"":12.01186477}},{""CONavn"":"""",""Vejnavn"":""H N Andersensvej"",""Husnummer"":""117"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":""0A3F50A9-F91F-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2020-04-01T00:00:00.0+01:00"",""Slutdato"":""2021-01-01T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.96325195,""Laengdegrad"":11.86334321}},{""CONavn"":"""",""Vejnavn"":""Birkemosevej"",""Husnummer"":""9E"",""Etage"":""1"",""SideDoer"":""th"",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3400"",""Postdistrikt"":""Hillerød"",""DarAdresse"":""0A3F50A9-D2B9-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2021-01-01T00:00:00.0+01:00"",""Slutdato"":""2021-10-31T00:00:00.0+01:00"",""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.93716282,""Laengdegrad"":12.31088292}},{""CONavn"":"""",""Vejnavn"":""H N Andersensvej"",""Husnummer"":""117"",""Etage"":null,""SideDoer"":"""",""Bygningsnummer"":"""",""Bynavn"":"""",""Postnummer"":""3390"",""Postdistrikt"":""Hundested"",""DarAdresse"":""0A3F50A9-F91F-32B8-E044-0003BA298018"",""Landekode"":""5100"",""Processed"":0,""CreatedDateTime"":""2023-02-21T04:01:57.6+01:00"",""Startdato"":""2021-10-31T00:00:00.0+01:00"",""Slutdato"":null,""UdenlandskAdresse"":false,""Adresselinje1"":"""",""Adresselinje2"":"""",""Adresselinje3"":"""",""Adresselinje4"":"""",""Adresselinje5"":"""",""Adresselinje6"":"""",""GeokoordinatStruktur"":{""Breddegrad"":55.96325195,""Laengdegrad"":11.86334321}}]', 0, getdate()", _testPerson.CivilRegistrationIdentifier);
            await dbHelper.Insert("Event.BorgerstamdataOpdateretEvent_v2", new
            {
                PersonNummer = _testPerson.CivilRegistrationIdentifier,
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
}