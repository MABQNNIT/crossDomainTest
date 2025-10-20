using FluentAssertions.Primitives;

namespace Star.CrossDomainTest.Tests.TestDataBuilder;

public static class Extensions
{
    public static AndConstraint<TAssertions> BeBetween<TAssertions>(this DateTimeAssertions<TAssertions> self, DateTime startTime, DateTime endTime, string because = "", params object[] becauseArgs)
        where TAssertions : DateTimeAssertions<TAssertions>
    {
        return self.BeAfter(startTime, because, becauseArgs).And.BeBefore(endTime, because, becauseArgs);
    }
}
