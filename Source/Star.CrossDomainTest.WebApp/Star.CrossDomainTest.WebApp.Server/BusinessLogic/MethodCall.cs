using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.Server.BusinessLogic
{
    [DebuggerDisplay("{Method}")]
    public class MethodCall
    {
        public MethodCall(string method, string methodId, IEnumerable<ParameterValue> parameters)
        {
            Method = method;
            MethodId = methodId;
            Parameters = parameters;
        }

        public string Method { get; }
        public string MethodId { get; }
        public IEnumerable<ParameterValue> Parameters { get; }
    }
}