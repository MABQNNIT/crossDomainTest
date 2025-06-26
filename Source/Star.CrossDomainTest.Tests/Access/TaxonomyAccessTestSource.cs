using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

namespace Star.CrossDomainTest.Tests.Access;

public class TaxonomyAccessTestSource
{
    //private static string JobCenterGentofte = AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte();
    private static TaxonomyDefaultDataProvider Data = new();

    public static IEnumerable<TestCaseData> TaxonomyTestCases
    {
        get
        {
            yield return new(new ScopesAndAccessTestData
            {
                TestAction = async (executor) => await executor.InTaxonomy().AsCitizen().Call(x => x.EscoStar.V2.GetOccupations(string.Empty)),
                ShouldHaveAccess = false,
                TestCaseDescription = "InTaxonomy().AsCitizen().Call(x => x.EscoStar.V2.GetOccupations"
            });
            //yield return new(new ScopesAndAccessTestData
            //{
            //    TestAction = async (executor) => await executor.InTaxonomy().AsJobCenter(JobCenterGentofte).Call(x => x.EscoStar.V2.GetOccupations(string.Empty)),
            //    ShouldHaveAccess = true,
            //    TestCaseDescription = "InTaxonomy().AsJobCenter(JobCenterGentofte).Call(x => x.EscoStar.V2.GetOccupations"
            //});
            yield return new(new ScopesAndAccessTestData
            {
                TestAction = async (executor) => await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupations(string.Empty)),
                ShouldHaveAccess = true,
                TestCaseDescription = "InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupations"
            });
        }
    }
}
