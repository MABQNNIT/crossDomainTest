//using Star.AuthAccessEngine.CrossDomainTest;

namespace Star.CrossDomainTest.Common;

public sealed class TestPersonCreatorCompletedEventArgs : EventArgs
{
    public string CreatorName { get; }
    public string Cpr { get; }
    public TimeSpan Duration { get; }

    public TestPersonCreatorCompletedEventArgs(string creatorName, string cpr, TimeSpan duration)
    {
        CreatorName = creatorName;
        Cpr = cpr;
        Duration = duration;
    }
}
