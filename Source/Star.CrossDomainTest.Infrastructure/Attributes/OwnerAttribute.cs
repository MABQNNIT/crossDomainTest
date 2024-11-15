using NUnit.Framework;
using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.Attributes
{
    // Target has to be method or Azure DevOps cannot figure out displaying owner on test results
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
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
