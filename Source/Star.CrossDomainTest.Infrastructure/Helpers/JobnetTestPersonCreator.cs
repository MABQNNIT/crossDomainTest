using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using System;
using System.Threading.Tasks;
using System.Transactions;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class JobnetTestPersonCreatorResult
    {
        public JobnetTestPersonCreatorResult(int jobnetAccountId)
        {
            JobnetAccountId = jobnetAccountId;
        }

        public int JobnetAccountId { get; }
    }

    public class JobnetTestPersonCreator
    {
        public JobnetTestPersonCreator(string connectionString)
        {
            _connectionString = connectionString;
        }

        private readonly string _connectionString;

        //private string? _jobnetAccountId = null;

        //public JobnetTestPersonCreator WithCpr(string cpr)
        //{
        //    _cpr = cpr;
        //    return this;
        //}

        public async Task<JobnetTestPersonCreatorResult> Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
        {
            var dbHelper = new DbHelper(_connectionString);

            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                int maxJobnetAccountId = await dbHelper.ReadSingle("select max(iKundnummer) Id from tSokande", new { }, x => (int)x["Id"]);

                int jobnetAccountId = maxJobnetAccountId + 1;

                await dbHelper.Insert("dbo.Person", new
                {
                    Id = jobnetAccountId,
                    CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier
                });

                await dbHelper.Insert("dbo.tSokande", new
                {
                    //iSokandeID = 5234417,
                    chPersonnummer = 04031994,
                    chFornamn = "Fornavn",
                    chMellannamn = "Mellemnavn",
                    chEfternamn = "Efternavn",
                    chGatuadress = "Hovedgaden 2",
                    chPostnummer = 6261,
                    chPostort = "Bredebro",
                    iLandID = 58,
                    chEpostAdress = $"{Guid.NewGuid().ToString().Replace("-", "").Remove(10).ToLower()}@mail.dk",
                    chHemsidaURL = "www.hjem.dk",
                    iKon = 1,
                    iRegistreringsstatus = 0,
                    dtSenastInloggad = DateTime.Now,
                    dtSenastAndrad = DateTime.Now,
                    dtRegistrerad = DateTime.Now,
                    dtAvregistrering = DateTime.Now,
                    iKundnummer = jobnetAccountId,
                    iPostortID = 0,
                    iSiS = 0,
                    iFullstandig = 0,
                    iOBSStatus = 2,
                    dtSentToOBS = DateTime.Now,
                    iArkiv = 0,
                    iAntalHandlaggare = 0,
                    GeneralQualification = 0,
                    ComputerQualification = 0,
                    IsProtectedAddress = 0,
                    HasNoWorkExperience = 0,
                    //Wgs84Latitude = "5.493530430000000e+001",
                    //Wgs84Longitude = "8.869172050000000e+000",
                    AllowCustomLogin = 1,
                });

                int sokandeId = await dbHelper.ReadSingle("select iSokandeID from tSokande with(nolock) where iKundnummer = @JobnetAccountId", new { JobnetAccountId = jobnetAccountId }, x => (int)x["iSokandeID"]);



                await dbHelper.Insert("dbo.tPersonNemLogin", new
                {
                    iSokandeID = sokandeId,
                    UUID = Guid.NewGuid(),
                    CPR = testPerson.CivilRegistrationIdentifier,
                });

                await dbHelper.Insert("tSokandeAnmald", new
                {
                    iSokandeID = sokandeId,
                    dtAndraLosenordSenast = DateTime.Now,
                    chLosenord = Guid.NewGuid().ToString().Replace("-", "").ToLower(),
                    bBrevSkickat = 0,
                    bSokandeSakerhetsStatus = 1,
                    dtAnmaldDatum = DateTime.Now,
                    dtAvAnmaldDatum = DateTime.Now,
                    bShowDagpengeLedighed = 0
                });

                await dbHelper.Insert("tSokandeCustomLogin", new
                {
                    iSokandeID = sokandeId,
                    Username = "CrossDomainTest2",
                    Password = "$s2$32768$8$1$tnZ/KHYVAhrZbtxDvCMdWWPd9T1wctJg46qBcO/93g0=$DYdZ8kBqBPHz3fMsxtfSrImNwPzAQZvTV+eFQehD3WQ=",
                    LastUpdated = DateTime.Now,
                });

                //await dbHelper.Insert("dbo.CvLogin", new
                //{
                //    iSokandeID = sokandeId,
                //    LoginDate = DateTime.Now,
                //    SystemLogin = 0,
                //    IP = "185.210.236.134",
                //    AuthText = "",
                //});

                //await dbHelper.Insert("dbo.CvLogin", new
                //{
                //    iSokandeID = 5234417,
                //    LoginDate = DateTime.Now,
                //    SystemLogin = 1,
                //});

                //await dbHelper.Insert("dbo.tSokandeAnmald", new
                //{
                //    iSokandeID = sokandeId,
                //    dtAndraLosenordSenast = DateTime.Now,
                //    bSokandeSakerhetsStatus = 1,
                //    dtAnmaldDatum = DateTime.Now,
                //    bShowDagpengeLedighed = 1,
                //});

                //await dbHelper.Insert("dbo.tSokande_Audit", new
                //{
                //    iSokandeID = 5234417,
                //    chPersonnummer = 04031994,
                //    chFornamn = "Lise-Marit",
                //    chMellannamn = "Bundels Mustansar",
                //    chEfternamn = "Didion",
                //    chGatuadress = "Storegade 19",
                //    chPostnummer = 6261,
                //    chPostort = "Bredebro",
                //    iLandID = 58,
                //    chEpostAdress = "star@eksempel.dk",
                //    chHemsidaURL = "",
                //    iKon = 0,
                //    iRegistreringsstatus = 0,
                //    dtSenastInloggad = DateTime.Now,
                //    dtSenastAndrad = DateTime.Now,
                //    dtRegistrerad = DateTime.Now,
                //    dtAvregistrering = DateTime.Now,
                //    iKundnummer = 75234686,
                //    iPostortID = 4019,
                //    iSiS = 0,
                //    iFullstandig = 0,
                //    iOBSStatus = 2,
                //    dtSentToOBS = DateTime.Now,
                //    iArkiv = 0,
                //    iAntalHandlaggare = 0,
                //    GeneralQualification = 0,
                //    ComputerQualification = 0,
                //    IsProtectedAddress = 0,
                //    HasNoWorkExperience = 0,
                //    Wgs84Latitude = "5.493530430000000e+001",
                //    Wgs84Longitude = "8.869172050000000e+000",
                //    UpdatedBy = "ams_db_user",
                //    UpdatedOn = DateTime.Now,
                //    UpdateType = "U",
                //    AllowCustomLogin = 0,
                //});

                //await dbHelper.Insert("dbo.tSokande_Audit", new
                //{
                //    iSokandeID = 5234417,
                //    chPersonnummer = 04031994,
                //    chFornamn = "Lise-Marit",
                //    chMellannamn = "Bundels Mustansar",
                //    chEfternamn = "Didion",
                //    chGatuadress = "Storegade 19",
                //    chPostnummer = 6261,
                //    chPostort = "Bredebro",
                //    iLandID = 58,
                //    chEpostAdress = "star@eksempel.dk",
                //    chHemsidaURL = "",
                //    iKon = 0,
                //    iRegistreringsstatus = 0,
                //    dtSenastInloggad = DateTime.Now,
                //    dtSenastAndrad = DateTime.Now,
                //    dtRegistrerad = DateTime.Now,
                //    dtAvregistrering = DateTime.Now,
                //    iKundnummer = 75234686,
                //    iPostortID = 4019,
                //    iSiS = 0,
                //    iFullstandig = 0,
                //    iOBSStatus = 2,
                //    dtSentToOBS = DateTime.Now,
                //    iArkiv = 0,
                //    iAntalHandlaggare = 0,
                //    GeneralQualification = 0,
                //    ComputerQualification = 0,
                //    IsProtectedAddress = 0,
                //    HasNoWorkExperience = 0,
                //    Wgs84Latitude = "5.493530430000000e+001",
                //    Wgs84Longitude = "8.869172050000000e+000",
                //    UpdatedBy = "ams_db_user",
                //    UpdatedOn = DateTime.Now,
                //    UpdateType = "U",
                //    AllowCustomLogin = 0,
                //});

                scope.Complete();

                return new JobnetTestPersonCreatorResult(jobnetAccountId);
            }
        }
    }
}