namespace Star.CrossDomainTest.ClientApiGenerator;

public class CollectionHelper
{
    public static string GetPropertiesAsString<TEntity>(IEnumerable<TEntity> collection, Func<TEntity, string> predicate,
        string separator = ", " )
    {
        var enumerable = collection.Select(predicate);
        return string.Join("separator", enumerable);
    }
}