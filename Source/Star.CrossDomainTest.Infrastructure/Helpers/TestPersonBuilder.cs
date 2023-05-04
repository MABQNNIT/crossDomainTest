using Star.CrossDomainTest.Infrastructure.Helpers.Container;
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
        private readonly List<Action> _actions = new();

        private TestPersonBuilder(ContainerEnvironmentBuilder? containerEnvironmentBuilder)
        {
            if (containerEnvironmentBuilder is not null)
            {
                _jobSearchTestPersonCreator = JobSearchTestPersonCreatorFactory.Create(Constants.GetJobSearchUserConnectionString(true, containerEnvironmentBuilder.JobSearch!.Database!));
            }
        }

        public static TestPersonBuilder Create(ContainerEnvironmentBuilder builder)
        {
            return new TestPersonBuilder(builder);
        }

        public static TestPersonBuilder Empty()
        {
            return Create(null);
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

        public async Task<ITestPerson> Build(ContainerEnvironmentBuilder builder)
        {
            string cpr = _cpr ?? new RandomCprGenerator().Generate(_age, cpr => false);

            ISecurityContext securityContext = new SecurityContextBuilder()
                .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
                .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
                .WithCaller("IntTest", "IntTest", null, RequestUserTypeCodeList.Caseworker)
                .Build();

            IBuilderInput input = new BuilderInput(cpr);

            //only insert data into this container if it is a part of the environment. 
            if (builder.JobSearch?.Database?.Name is not null && builder.HasItem(x => x.Container.Name.Contains(builder.JobSearch.Database.Name)))
            {
                await _jobSearchTestPersonCreator.Create(input, securityContext);
            }

            foreach (var action in _actions)
            {
                action();
            }

            return new TestPerson(cpr, _jobCenterCode ?? "10100", _unemploymentFundCode ?? "42");
        }
    }
}