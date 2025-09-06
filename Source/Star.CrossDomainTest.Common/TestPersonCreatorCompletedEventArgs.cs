using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common;

public sealed class TestPersonCreatorCompletedEventArgs : EventArgs
{
    public StarApplication Application { get; }
    public string Cpr { get; }
    public TimeSpan Duration { get; }

    public TestPersonCreatorCompletedEventArgs(StarApplication application, string cpr, TimeSpan duration)
    {
        Application = application;
        Cpr = cpr;
        Duration = duration;
    }
}
