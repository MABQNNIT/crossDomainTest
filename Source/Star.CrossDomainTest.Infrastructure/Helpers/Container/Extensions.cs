//using Star.Foundation.EventBroker.Shared.Configuration;
//using Star.Foundation.Framework.Configuration;
//using System.Linq.Expressions;
//using System.Runtime.CompilerServices;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

//public static class Extensions
//{
 
//    private static string GetContainerName<T>(Expression<Func<T?>> expression)
//        where T : class
//    {
//        if (expression.Body is MemberExpression memberExp)
//        {
//            var className = memberExp.Member.DeclaringType?.Name;
//            var propertyName = memberExp.Member.Name;
//            return $"{className}.{propertyName}";
//        }

//        throw new ArgumentException("Expression should represent a member access.");
//    }


//    public static RabbitMqConfiguration GetRabbitMqConfiguration(string host)
//    {
//        return new RabbitMqConfiguration
//        {
//            VirtualHost = "/",
//            HostName = host,
//            Password = Constants.RabbitMqPublisherUser.Password,
//            UserName = Constants.RabbitMqPublisherUser.UserName
//        };
//    }
//}