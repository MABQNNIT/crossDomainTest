using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiClassInfoFactory
{
    public ClientApiClassInfo GetClassInfo(Type type)
    {
        var methodInfos = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
        var clientApiMethodInfos = methodInfos
            .Where(m => 
                m.MemberType == MemberTypes.Method 
                && m.IsSpecialName == false // filter property methods eg. Get_MyProperty().
                && m.DeclaringType != typeof(object)) // filter methods defined by Object, eg. Equals(), ToString().
            .Select(m => new ClientApiMethodInfo
            {
                Name = m.Name,
                ReturnType = GetReturnType(m.ReturnType),
                Parameters = m.GetParameters().Select(p => new ClientApiParameterInfo
                {
                    Name = p.Name,
                    ParameterType = p.ParameterType
                })
            });

        return new ClientApiClassInfo
        {
            Methods = clientApiMethodInfos
        };
    }

    private static string GetReturnType(Type m)
    {
        if (!m.IsConstructedGenericType) return m.Name;

        var propertyAsString = CollectionHelper.GetPropertiesAsString(m.GenericTypeArguments, x => x.FullName ?? x.Name);
        return $"{m.BaseType?.Name}<{propertyAsString.Trim()}>";

    }
}