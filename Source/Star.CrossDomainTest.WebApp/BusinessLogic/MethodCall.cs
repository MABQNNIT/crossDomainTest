using System.Diagnostics;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    [DebuggerDisplay("{Method}")]
    public class MethodCall
    {
        public MethodCall(string method, string methodId, IEnumerable<ParameterNameAndValue> parameters, IEnumerable<MethodCall> subMethodCalls)
        {
            Method = method;
            MethodId = methodId;
            Parameters = parameters;
            SubMethodCalls = subMethodCalls;
        }

        public string Method { get; }
        public string MethodId { get; }
        public IEnumerable<ParameterNameAndValue> Parameters { get; }
        public IEnumerable<MethodCall> SubMethodCalls { get; set; }
    }
}