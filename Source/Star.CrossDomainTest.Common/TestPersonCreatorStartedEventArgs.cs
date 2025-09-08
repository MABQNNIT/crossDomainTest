using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common;

public sealed class TestPersonCreatorStartedEventArgs : EventArgs
{
    public StarApplication Application { get; }
    public string Cpr { get; }
    public TimeSpan Duration { get; }

    public TestPersonCreatorStartedEventArgs(StarApplication application, string cpr)
    {
        Application = application;
        Cpr = cpr;
    }
}
