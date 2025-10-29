using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.Framework.Extensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.Reflection;

namespace Star.CrossDomainTest.Tests.FrameworkInternal;

public class InternalTests : TestBase
{
    [Test]
    [JiraIssue("TODO")]
    [UnitTest]
    [Owner(Team.Faellesteknisk)]
    public void VerifyDescriptionAttributeOnAllWithMethodsInTestPersonBuilder()
    {
        var methodsMissingADescription = typeof(CrossDomainTestPersonBuilder)
            .GetMethods()
            .Where(x => x.Name.StartsWith("With"))
            .Where(x => x.GetCustomAttribute<System.ComponentModel.DescriptionAttribute>() is null)
            .Select(x => x.Name)
            .ToArray();

        if (methodsMissingADescription.Any())
        {
            string errorMsg = $"Please add a [DescriptionAttribute] to these public With-methods in {nameof(CrossDomainTestPersonBuilder)}: " + string.Join(", ", methodsMissingADescription);
            Assert.Fail(errorMsg);
        }
    }

    [Test]
    [JiraIssue("TODO")]
    [UnitTest]
    [Owner(Team.Faellesteknisk)]
    public void VerifyAllTestMethodsHaveAnOwner()
    {
        IEnumerable<Type> testClasses = GetType().Assembly.GetExportedTypes()
            .Where(x => x.DescendsFrom<TestBase>())
            .Where(x => !x.IsAbstract)
            .ToArray();

        var temp = testClasses.First(x => x.Name == "PersonaTest");

        List<Type> nonComplientClasses = new List<Type>();

        foreach (Type testClass in testClasses)
        {
            if (!testClass.HasCustomAttribute<OwnerAttribute>())
            {
                var publicMethods = testClass.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (publicMethods.Any(x => !x.HasCustomAttribute<OwnerAttribute>()))
                {
                    nonComplientClasses.Add(testClass);
                }
            }
        }

        if (nonComplientClasses.Any())
        {
            string message = $"Owner-less testmethods found in the following classes: {Environment.NewLine}{string.Join(Environment.NewLine, nonComplientClasses.Select(x => x.FullName))}";
            Assert.Fail(message);
        }
    }
}