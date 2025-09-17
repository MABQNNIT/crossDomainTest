using Star.Foundation.Framework.Codelists;
using System.Collections;
using System.Reflection;

namespace Star.CrossDomainTest.CodeGenerator.ServiceResolving
{
    internal static class CodeListResolver
    {
        public static IEnumerable<Type> GetCodeListTypes(Type rootType)
        {
            if (rootType == null) throw new ArgumentNullException(nameof(rootType));

            var result = new HashSet<Type>();
            var visited = new HashSet<Type>();
            TraverseType(rootType, result, visited);
            return result.Distinct().Where(x => x.IsCodeList()).ToList();
        }

        private static void TraverseType(Type type, HashSet<Type> result, HashSet<Type> visited)
        {
            if (type == null) return;
            if (!visited.Add(type)) return; // already seen

            // If the type itself is an enum (or nullable enum), add it and stop.
            if (TryGetEnumType(type, out var enumType))
            {
                result.Add(enumType);
                return;
            }

            // If it's a collection, traverse its element types.
            if (IsCollectionType(type))
            {
                foreach (var elementType in GetElementTypes(type))
                {
                    if (TryGetEnumType(elementType, out var elemEnum))
                    {
                        result.Add(elemEnum);
                    }
                    else if (ShouldRecurseInto(elementType))
                    {
                        TraverseType(elementType, result, visited);
                    }
                }

                return; // collections don't have properties we care about beyond their elements
            }

            // For complex types: traverse their public instance properties.
            if (!ShouldRecurseInto(type)) return;

            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var propType = prop.PropertyType;

                if (TryGetEnumType(propType, out var propEnum))
                {
                    result.Add(propEnum);
                    continue;
                }

                if (IsCollectionType(propType))
                {
                    foreach (var elementType in GetElementTypes(propType))
                    {
                        if (TryGetEnumType(elementType, out var elemEnum))
                        {
                            result.Add(elemEnum);
                        }
                        else if (ShouldRecurseInto(elementType))
                        {
                            TraverseType(elementType, result, visited);
                        }
                    }
                }
                else if (ShouldRecurseInto(propType))
                {
                    TraverseType(propType, result, visited);
                }
            }
        }

        private static bool TryGetEnumType(Type type, out Type enumType)
        {
            if (type.IsEnum)
            {
                enumType = type;
                return true;
            }

            var underlying = Nullable.GetUnderlyingType(type);
            if (underlying != null && underlying.IsEnum)
            {
                enumType = underlying;
                return true;
            }

            enumType = null!;
            return false;
        }

        private static bool IsCollectionType(Type type)
        {
            if (type == typeof(string)) return false; // string implements IEnumerable<char>, but treat as scalar
            if (type.IsArray) return true;

            // IEnumerable (non-generic) or any IEnumerable<T>
            return typeof(IEnumerable).IsAssignableFrom(type);
        }

        private static IEnumerable<Type> GetElementTypes(Type type)
        {
            if (type == typeof(string)) yield break;

            if (type.IsArray)
            {
                var elem = type.GetElementType();
                if (elem != null) yield return elem;
                yield break;
            }

            // Include the type itself so we catch cases like IEnumerable<T> directly on the type
            var candidates = type.GetInterfaces().Concat(new[] { type });

            foreach (var it in candidates)
            {
                if (it.IsGenericType && it.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                {
                    var elem = it.GetGenericArguments()[0];

                    // If element is KeyValuePair<K,V>, traverse into its properties (Key/Value) by returning the generic args too.
                    if (elem.IsGenericType && elem.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
                    {
                        var kvArgs = elem.GetGenericArguments();
                        foreach (var t in kvArgs) yield return t;
                    }
                    else
                    {
                        yield return elem;
                    }
                }
            }
        }

        private static bool ShouldRecurseInto(Type type)
        {
            // Avoid primitive-like leaves
            if (type.IsPrimitive) return false;
            if (type == typeof(string)) return false;
            if (type == typeof(decimal)) return false;
            if (type == typeof(DateTime) || type == typeof(DateTimeOffset)) return false;
            if (type == typeof(Guid)) return false;
            if (type == typeof(TimeSpan)) return false;

            if (type.IsEnum) return false;

            // Value types (structs) that are not primitive/enum can have properties (e.g., custom structs)
            if (type.IsValueType) return true;

            // Classes and records: yes
            if (type.IsClass) return true;

            return false;
        }
    }
}