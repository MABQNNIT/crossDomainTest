using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    [DebuggerDisplay("{Team}")]
    public class OwnerAttribute(Team team) : Attribute
    {
        public Team Team { get; } = team;
    }
}
