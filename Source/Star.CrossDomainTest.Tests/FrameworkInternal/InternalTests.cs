using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.Reflection;

namespace Star.CrossDomainTest.Tests.FrameworkInternal;

public class InternalTests : TestBase
{
    [Test]
    [JiraIssue("TODO")]
    [Owner(Team.Faellesteknisk)]
    public void EnsureDescriptionAttributeOnAllWithMethodsInTestPersonBuilder()
    {
        var methodsMissingADescription = typeof(TestPersonBuilder)
            .GetMethods()
            .Where(x => x.Name.StartsWith("With"))
            .Where(x => x.GetCustomAttribute<System.ComponentModel.DescriptionAttribute>() is null)
            .Select(x => x.Name)
            .ToArray();

        if (methodsMissingADescription.Any())
        {
            string errorMsg = $"Please add a [DescriptionAttribute] to these public With-methods in {nameof(TestPersonBuilder)}: " + string.Join(", ", methodsMissingADescription);
            Assert.Fail(errorMsg);
        }
    }
}