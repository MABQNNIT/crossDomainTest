//using System.Reflection;

//namespace Star.CrossDomainTest.Infrastructure;

//// See https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/enumeration-classes-over-enum-types
//public abstract class Enumeration : IComparable
//{
//    public string Name { get; }

//    public int Id { get; }

//    protected Enumeration(int id, string name) => (Id, Name) = (id, name);

//    public override string ToString() => Name;

//    public static IEnumerable<T> GetAll<T>() where T : Enumeration =>
//        typeof(T).GetFields(BindingFlags.Public |
//                            BindingFlags.Static |
//                            BindingFlags.DeclaredOnly)
//                 .Select(f => f.GetValue(null))
//                 .Cast<T>();

//    public override bool Equals(object obj)
//    {
//        if (obj is not Enumeration otherValue)
//        {
//            return false;
//        }

//        var typeMatches = GetType().Equals(obj.GetType());
//        var valueMatches = Id.Equals(otherValue.Id);

//        return typeMatches && valueMatches;
//    }

//    public override int GetHashCode() => Id.GetHashCode();

//    public static T FromValue<T>(int id) where T : Enumeration, new()
//        => parse<T, int>(id, nameof(id), item => item.Id == id);

//    public static T FromDisplayName<T>(string name) where T : Enumeration, new()
//        => parse<T, string>(name, nameof(name), item => item.Name == name);

//    private static T parse<T, K>(K value, string description, Func<T, bool> predicate) where T : Enumeration, new()
//    {
//        var matchingItem = GetAll<T>().FirstOrDefault(predicate);

//        if (matchingItem == null)
//        {
//            var message = string.Format("'{0}' is not a valid {1} in {2}", value, description, typeof(T));
//            throw new ApplicationException(message);
//        }

//        return matchingItem;
//    }

//    public int CompareTo(object? obj) => Id.CompareTo(((Enumeration)obj).Id);
//}