using Microsoft.Playwright;

namespace Star.CrossDomainTest.Tests.Jobnet;

public static class JoblogHelper
{
    public static async Task VerifyCreatedJoblog(TestExecutor executor, string stilling)
    {
        IEnumerable<JobSearch.ClientApi.Shared.JobsoegningsstatusTypeCodeList> st = new List<JobSearch.ClientApi.Shared.JobsoegningsstatusTypeCodeList>();
        var entries = await executor.InJobSearch().AsStar().Call(x => x.Joblog.V1.GetEntries(null, null, st, null, null, ""));
        bool doesExist = entries.ReturnValue.JobSearchEntryCollection.Any(x => x.Title == stilling);
        Assert.That(doesExist, Is.True);
    }
}