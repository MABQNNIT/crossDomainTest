using Star.Foundation.WebApiCore.TestSuite.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Tests;
using Star.Foundation.WebApiCore.TestSuite.Tests.Files;

namespace Star.CrossDomainTest.Tests.FrameworkInternal
{
    public class StarCodeConventionsTest
    {
        [Test]
        public void VerifyFiles()
        {
            StarCodeConventionsTestBase.StarCodeConvention_VerifyFiles(PathUtil.GetRepositoryRootDirectory(), [
                new NoUseOfRealCprNumbersInSourceCode(
                    "TestUpload1.pdf", 
                    "TestUpload2.pdf", 
                    "TestUpload3.pdf", 
                    "PersonStatusService_20_VariablePersonStatus.xml", 
                    "PersonAdvancedSearchService_3_PersonAdvancedSearch.xml",
                    "FakeCprRegistry.cs" //seems to be legal numbers
                    )
            ]);
        }
    }
}
