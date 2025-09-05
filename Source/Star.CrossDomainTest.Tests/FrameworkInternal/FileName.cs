using System.Reflection;
using Star.Foundation.TestFramework;
using Star.Foundation.WebApiCore.TestSuite.Tests;
using Star.Foundation.WebApiCore.TestSuite.Tests.Files;

namespace Star.CrossDomainTest.Tests.FrameworkInternal
{
    public class StarCodeConventionsTest : StarCodeConventionsTestBase
    {
        protected override IEnumerable<Assembly> GetDomainModelAssemblies()
        {
            yield break;
        }

        protected override IEnumerable<Assembly> GetCodeListAssemblies()
        {
            yield break;
        }

        protected override IEnumerable<Assembly> GetTestAssemblies()
        {
            yield return GetType().Assembly;
        }

        protected override Assembly? GetEventsAssembly()
        {
            return null;
        }

        protected override Assembly? GetCrossDomainTestAssembly()
        {
            return null;
        }

        protected override IEnumerable<Assembly> GetDataAccessAssemblies()
        {
            yield break;
        }

        protected override IEnumerable<Assembly> GetBusinessLogicAssemblies()
        {
            yield break;
        }

        protected override IEnumerable<Assembly> GetMigrationsAssemblies()
        {
            yield break;
        }

        protected override Assembly? GetWebApiAssembly()
        {
            return null;
        }

        protected override IEnumerable<Assembly> GetRemainingAssemblies()
        {
            yield break;
        }

        protected override string GetConnectionString()
        {
            throw new NotSupportedException("CrossDomainTest does not have it's own database");
        }

        protected override ITestExecutor CreateTestExecutorForDeceasedCitizen()
        {
            throw new NotSupportedException("CrossDomainTest does support this");
        }

        public override Type GetExceptionManagerCodeClass()
        {
            throw new NotSupportedException("CrossDomainTest does support this");
        }
    }
}
