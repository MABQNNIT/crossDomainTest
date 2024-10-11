using NUnit.Framework;
using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    [DebuggerDisplay("{Team}")]
    public class OwnerAttribute : PropertyAttribute
    {
        public OwnerAttribute(Team team) : base("Owner", team.ToString())
        {
            Team = team;
        }

        public Team Team { get; }
    }
}
