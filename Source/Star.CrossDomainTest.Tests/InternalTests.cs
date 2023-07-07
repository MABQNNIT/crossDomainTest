using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.Helpers;

namespace Star.CrossDomainTest.Tests;

public class InternalTests
{
    [Test]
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