using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Tests.Jobnet;

public static class JoblogHelper
{
    public static async Task VerifyCreatedJoblog(TestExecutor executor, string stilling)
    {
        IEnumerable<JobsoegningsstatusTypeCodeList> st = new List<JobsoegningsstatusTypeCodeList>();
        var entries = await executor.InJobSearch().AsStar().Call(x => x.Joblog.V1.GetEntries(null, null, st, null, null, ""));
        bool doesExist = entries.ReturnValue.JobSearchEntryCollection.Any(x => x.Title == stilling);
        Assert.That(doesExist, Is.True);
    }
}