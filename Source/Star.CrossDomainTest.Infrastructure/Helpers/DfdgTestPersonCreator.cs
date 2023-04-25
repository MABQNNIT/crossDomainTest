using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class DfdgTestPersonCreator : ITestPersonCreator
    {
        //private string? _cpr = null;
        private int? _jobnetAccountId = null;
        private readonly List<Func<DbHelper, Task>> _actions = new List<Func<DbHelper, Task>>();
        private readonly string _connectionString;

        public DfdgTestPersonCreator(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool DoesPersonAlreadyExist(string cpr)
        {
            return new DbHelper(_connectionString).Select("tblCprPersonId", new { CivilRegistrationIdentifier = cpr }, x => x).GetAwaiter().GetResult().Any();
        }


        //public DfdgTestPersonCreator WithCpr(string cpr)
        //{
        //    _cpr = cpr;
        //    return this;
        //}

        public DfdgTestPersonCreator WithJobnetAccountId(int jobnetAccountId)
        {
            _jobnetAccountId = jobnetAccountId;
            return this;
        }

        public async Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
        {
            string connectionString = @"server=STARGENDBS3AC\T14;User=pjaktass;password=1Kamel2Pukler;database=BrokerServices;Pooling=true;Max Pool Size=60;Min Pool Size=20;TrustServerCertificate=True";
            //string connectionString = @"server=localhost\SQLEXPRESS;Integrated Security=SSPI;database=BrokerServices;Pooling=true;Max Pool Size=60;Min Pool Size=20;TrustServerCertificate=True";
            var dbHelper = new DbHelper(connectionString);

            await dbHelper.Insert("tblCprPersonId", new
            {
                CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier
            });

            int personId = await dbHelper.SelectSingle("tblCprPersonId", new { CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier }, x => (int)x["PersonId"]);

            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                _actions.Add(x => x.Insert("tblCprCore", new
                {
                    CivilregistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    CivilregistrationStatusCode = 1,
                    PersonGivenName = "PersonGivenName",
                    PersonMiddleName = "PersonMiddleName",
                    PersonSurName = "PersonSurName",
                    MartialStatusCode = 2,
                    PersonGenderCode = 1,
                    PersonOriginCode = 1,
                    NordicCitizen = true,
                    DateOfBirth = DateTime.Now,
                    Age = 25,
                    CitizenshipCode = 5100,
                    //ImmigrationDate = ,
                    CivilregistrationStatusEventDate = DateTime.Now,
                }));

                _actions.Add(x => x.Insert("tblCprAuthority", new
                {
                    CivilregistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    MunicipalityCode = 0,
                    JobcenterIdentifier = 0,
                    MunicipalityWSRMDestinationId = 93,
                    JobcenterWSRMDestinationId = 210,
                    Eventdate = DateTime.Now
                }));

                _actions.Add(x => x.Insert("tblCprAddress", new
                {
                    AddressId = Guid.NewGuid(),
                    CivilregistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    PersonAddressType = 0,
                    StreetName = "Egensevej",
                    StreetBuildingIdentifier = "24B",
                    //FloorIdentifier = NULL,
                    SuiteIdentifier = "",
                    PostCodeIdentifier = 9280,
                    DistrictName = "Storvorde",
                    //CoName = "",
                    CreationDate = DateTime.Now,
                    DistrictSubDivisionIdentifier = "Mou",
                    //MailDeliverySublocation = "",
                    //StreetNameForAddressingName = "",
                    SentToJobnet = 0,
                    //AddressGeoLocation = "",
                }));

                _actions.Add(x => x.Insert("tblPersonStatusContactGroup", new
                {
                    ContactGroupIdentifier = Guid.NewGuid(),
                    CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    ContactGroupTypeIdentifier = 1,
                    StartDate = DateTime.Today,
                    RegistrationUpdated = false,
                    RegistrationDate = DateTime.Now,
                    EventDate = DateTime.Now,
                    AuthorityTypeId = 5,
                    AuthorityCode = 2,
                    CaseWorkerRID = "CVR:29973334-RID:9100000000492",
                    PersonCaseStatus = 1,
                    ContactGroupEventTime = DateTime.Now,
                    IsLatest = true
                }));

                _actions.Add(x => x.Insert("tblPersonStatusEnrollment", new
                {
                    CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    EnrollmentDate = DateTime.Now,
                    ClientCategoryTypeId = 1,
                    CurrentUnemploymentStatusId = 0,
                    UnemploymentFundId = 53,
                    UnemploymentFundBranchId = 531801,
                    UnemploymentInsuranceCategoryId = 0,
                    TagEnrolled = false,
                    TagCancelled = false,
                    EnrollmentIdentifier = Guid.NewGuid(),
                    Jobnetflag = false,
                    NoSelfActivatingCodeNeeded = false,
                    EnrollmentWarningSourceDate = new DateTime(1900, 1, 1),
                    Eventdate = DateTime.Now,
                    CreatedDateTime = DateTime.Now,
                    UpdatedDateTime = DateTime.Now,
                    RegistrationDateTime = DateTime.Now,
                    ActiveOrganisationTypeIdentifier = 5,
                    ActiveOrganisationCode = 2,
                    UserOrganisationTypeIdentifier = 5,
                    UserOrganisationCode = 2,
                    UserTypeIdentifier = 2,
                    UserIdentifier = "CVR:29973334-RID:9100000000492",
                    UserFullName = "John Doe",
                    UserEmail = "test@star.dk",
                    IsLatest = true
                }));

                _actions.Add(x => x.Insert("tblPersonStatusCategory", new
                {
                    PersonCategoryIdentifier = Guid.NewGuid(),
                    PersonId = personId,
                    IncidentDate = DateTime.Now,
                    RegistrationDate = DateTime.Now,
                    AuthorityTypeId = 5,
                    AuthorityCode = 2,
                    CaseWorkerRID = "CVR:29973334-RID:9100000000492",
                    ExternalRegistrationDate = DateTime.Now,
                    IsLatest = true,
                    CreatedDateTime = DateTime.Now,
                    UserFullName = "John Doe",
                    RequestUserTypeIdentifier = 2,
                    UserEmail = "test@star.dk",
                    UserOrganisationTypeIdentifier = 5,
                    UserOrganisationCode = 2
                }));

                _actions.Add(x => x.Insert("tblCVStatus", new
                {
                    CVStatusId = Guid.NewGuid(),
                    CivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    CVCustomerNumber = _jobnetAccountId.Value,
                    DateCreated = DateTime.Now,
                    CVStatusIdentifier = 1,
                    CVAvailability = 1,
                    CVStatusEventDate = DateTime.Now,
                    CVStatusAuthorityTypeId = 5,
                    CVStatusAuthorityCode = 4,
                    CVStatusUserIdentifier = "9000000000102",
                    CVAvailabilityEventDate = DateTime.Now,
                    CVAvailabilityAuthorityTypeId = 5,
                    CVAvailabilityAuthorityCode = 4,
                    CVAvailabilityUserIdentifier = "9000000000102"
                }));

                _actions.Add(x => x.Insert("tblUnemploymentFundMembership", new
                {
                    MembershipIdentifier = Guid.NewGuid(),
                    PersonCivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                    MembershipStartDate = DateTime.Today,
                    UnemploymentFundCode = 53,
                    UnemploymentFundBranchCode = 531801,
                    eventdate = DateTime.Now,
                    OrganisationTypeId = 2,
                    OrganisationCode = 53,
                    CaseWorkerRid = "wow",
                    InsuranceCategory = 0,
                    InsuranceBenefitStartDate = DateTime.Today
                }));

                foreach (Func<DbHelper, Task> action in _actions)
                {
                    await action(dbHelper);
                }

                scope.Complete();
            }
        }
    }
}