using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class BrokerServicesTestPersonCreator : IBrokerServicesTestPersonCreator
{
    private readonly string _connectionString;
    private readonly List<Func<DbHelper, IBuilderInput, Task>> _actions = new List<Func<DbHelper, IBuilderInput, Task>>();

    public BrokerServicesTestPersonCreator(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IBrokerServicesTestPersonCreator WithJobCenter(string jobCenterCode)
    {
        _actions.Add(async (dbHelper, testPerson) =>
        {
            await dbHelper.Insert("tblCprAuthority", new
            {
                CivilregistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                MunicipalityCode = "101",
                JobcenterIdentifier = jobCenterCode,
                MunicipalityWSRMDestinationId = 66,
                JobcenterWSRMDestinationId = 156,
                Eventdate = DateTime.Now
            });
        });

        return this;
    }

    public IBrokerServicesTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate)
    {
        _actions.Add(async (dbHelper, testPerson) =>
        {
            await dbHelper.Insert("tblUnemploymentFundMembership", new
            {
                MembershipIdentifier = Guid.NewGuid(),
                PersonCivilRegistrationIdentifier = testPerson.CivilRegistrationIdentifier,
                MembershipStartDate = startDate,
                UnemploymentFundCode = unemploymentFundCode,
                UnemploymentFundBranchCode = unemploymentFundCode.PadRight(6, '0'),
                eventdate = DateTime.Now,
                OrganisationTypeId = (int)OrganisationTypeCodeList.AKasse,
                OrganisationCode = unemploymentFundCode,
                CaseWorkerRid = "Test",
                InsuranceCategory = 0,
            });
        });

        return this;
    }

    public async Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
    {
        var dbHelper = new DbHelper(_connectionString);

        foreach (Func<DbHelper, IBuilderInput, Task> action in _actions)
        {
            await action(dbHelper, testPerson);
        }
    }
}
