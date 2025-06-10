//using Castle.DynamicProxy;

//namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

//internal class FakeTestPersonBuilder<T> where T : class
//{
//    private readonly ProxyGenerator _generator = new();
//    private readonly List<MethodInvocation> _invocations = new();
//    private readonly Dictionary<Type, object> _returnValuesByType = new();
//    private Type _builderType;
//    private object _builderInstance;

//    public FakeTestPersonBuilder()
//    {
//        var interceptor = new InvocationLoggerInterceptor();
//        T proxy = _generator.CreateInterfaceProxyWithoutTarget<T>(interceptor);


//    }

//    public List<MethodInvocation> GetMethodInvocations() => _invocations;


//    public void Intercept(IInvocation invocation)
//    {
//        _invocations.Add(new MethodInvocation
//        {
//            MethodName = invocation.Method.Name,
//            Arguments = invocation.Arguments
//        });

//        if (invocation.Method.ReturnType == typeof(void))
//        {
//            return;
//        }

//        // Hvis det er builder-typen, returnér instansen selv
//        if (_builderType != null && invocation.Method.ReturnType == _builderType)
//        {
//            invocation.ReturnValue = _builderInstance;
//            return;
//        }

//        // Tjek brugerdefinerede returværdier
//        if (_returnValuesByType.TryGetValue(invocation.Method.ReturnType, out var returnValue))
//        {
//            invocation.ReturnValue = returnValue;
//        }
//        else
//        {
//            invocation.ReturnValue = GetDefault(invocation.Method.ReturnType);
//        }
//    }

//    //public void SetReturnForType<T>(T value)
//    //{
//    //    _returnValuesByType[typeof(T)] = value;
//    //}

//    //public void EnableReturnsSelf(Type builderType, object instance)
//    //{
//    //    _builderType = builderType;
//    //    _builderInstance = instance;
//    //}

//    public List<MethodInvocation> GetInvocations() => _invocations;

//    private static object GetDefault(Type type)
//    {
//        return type.IsValueType ? Activator.CreateInstance(type) : null;
//    }
//}
