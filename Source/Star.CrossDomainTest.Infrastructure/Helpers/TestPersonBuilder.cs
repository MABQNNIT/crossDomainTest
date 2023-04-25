using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Security;
using Star.Foundation.Security.Helpers;
using Star.JobSearch.CrossDomainTest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class TestPersonBuilder
    {
        private string? _jobCenterCode = null;
        private string? _unemploymentFundCode = null;
        private string? _cpr = null;
        private int _age = 25;
        private readonly IJobSearchTestPersonCreator _jobSearchTestPersonCreator;
        private readonly DfdgTestPersonCreator _dfdgTestPersonCreator;
        private readonly JobnetTestPersonCreator _jobnetTestPersonCreator;
        private readonly List<Action> _actions = new();

        private TestPersonBuilder()
        {
            _dfdgTestPersonCreator = new DfdgTestPersonCreator(@"server=STARGENDBS3AC\T14;User=pjaktass;password=1Kamel2Pukler;database=BrokerServices;Pooling=true;Max Pool Size=60;Min Pool Size=20;TrustServerCertificate=True");
            _jobnetTestPersonCreator = new JobnetTestPersonCreator(@"server=STARGENDBS3AC\T14;User=ams_db_user;password=}d[X~c2rKKu5au}7EDBQWu3?^;database=AMS_CV;Pooling=true;Max Pool Size=60;Min Pool Size=20;TrustServerCertificate=True");
            _jobSearchTestPersonCreator = JobSearchTestPersonCreatorFactory.Create(@"Server=stargendbs3ac\T14;Database=JobSearch ;User Id=Jobsearch_User;Password=q$a7%rUw6fqy;Trusted_Connection=False;Pooling=true;TrustServerCertificate=true");
        }

        public static TestPersonBuilder Create()
        {
            return new TestPersonBuilder();
        }

        public TestPersonBuilder WithCpr(string cpr)
        {
            _cpr = cpr;
            return this;
        }

        public TestPersonBuilder WithAge(int age)
        {
            _age = age;
            return this;
        }

        public TestPersonBuilder WithCv()
        {
            _jobSearchTestPersonCreator.WithCv(x => x.WithEverydayLifeInfo());
            return this;
        }

        public TestPersonBuilder WithPersonName()
        {
            _jobSearchTestPersonCreator.WithPersonName();
            return this;
        }

        public TestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
        {
            _jobSearchTestPersonCreator.WithPersonAddress(streetName: streetName, streetBuildingIdentifier: streetBuildingIdentifier, postCodeIdentifier: postCodeIdentifier, districtName: districtName);
            return this;
        }

        public TestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null)
        {
            _jobSearchTestPersonCreator.WithPersonAddress(coName, mailDeliverySublocationIdentifier, streetName, streetNameAbbreviated, streetBuildingIdentifier, floorIdentifier, suiteIdentifier, districtSubdivisionIdentifier, postOfficeBoxIdentifier, postCodeIdentifier, districtName, municipalityCode, protectedStartDate, protectedEndDate);
            return this;
        }

        public TestPersonBuilder WithContactGroup(ContactGroupCodeList contactGroup, DateTime startDate, DateTime? endDate)
        {
            _jobSearchTestPersonCreator.WithContactGroup((JobSearch.Cv.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);

            return this;
        }

        public TestPersonBuilder InJobCenter(string organisationCode)
        {
            _jobCenterCode = organisationCode;
            return this;
        }

        public async Task<ITestPerson> Build()
        {
            string cpr = _cpr ?? new RandomCprGenerator().Generate(_age, DoesPersonAlreadyExist);

            ISecurityContext securityContext = new SecurityContextBuilder()
                .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
                .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
                .WithCaller("IntTest", "IntTest", null, RequestUserTypeCodeList.Caseworker)
                .Build();

            IBuilderInput input = new BuilderInput(cpr);

            var result = await _jobnetTestPersonCreator.Create(input, securityContext);

            await _jobSearchTestPersonCreator.Create(input, securityContext);

            await _dfdgTestPersonCreator
                .WithJobnetAccountId(result.JobnetAccountId)
                .Create(input, securityContext);


            foreach (var action in _actions)
            {
                action();
            }

            return new TestPerson(cpr, _jobCenterCode ?? "10100", _unemploymentFundCode ?? "42");
        }

        private bool DoesPersonAlreadyExist(string cpr)
        {
            bool personExists = _dfdgTestPersonCreator.DoesPersonAlreadyExist(cpr);
            return personExists;
        }
    }
}