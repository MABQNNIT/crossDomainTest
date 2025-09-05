//using Star.AuthAccessEngine.CrossDomainTest;

namespace Star.CrossDomainTest.Common;

public sealed class TestPersonCreatorStartedEventArgs : EventArgs
{
    public string CreatorName { get; }
    public string Cpr { get; }

    public TestPersonCreatorStartedEventArgs(string creatorName, string cpr)
    {
        CreatorName = creatorName;
        Cpr = cpr;
    }
}
