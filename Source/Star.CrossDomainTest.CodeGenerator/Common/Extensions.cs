namespace Star.CrossDomainTest.CodeGenerator.Common
{
    internal static class Extensions
    {
        private static readonly Dictionary<Type, string> _typeMap = new Dictionary<Type, string>
        {
            { typeof(string), "string" },
            { typeof(DateTime), "DateTime" },
            { typeof(int), "int" },
            { typeof(long), "long" },
            { typeof(short), "short" },
            { typeof(float), "float" },
            { typeof(double), "double" },
            { typeof(decimal), "decimal" }
        };

        public static string Format(this Type type)
        {
            if (type.IsGenericType)
            {
                if (type.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    return type.GetGenericArguments().Single().Format() + "?";
                }

                if (type.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    return $"Task<{type.GetGenericArguments().Single().Format()}>";
                }

                if (typeof(System.Collections.IEnumerable).IsAssignableFrom(type))
                {
                    Type[] genericArguments = type.GetGenericArguments();
                    return $"{type.Name.Split('`')[0]}<{string.Join(", ", genericArguments.Select(x => x.Format()))}>";
                }
            }

            if (_typeMap.ContainsKey(type))
            {
                return _typeMap[type];
            }

            return type.Name;
        }

        public static bool In<T>(this T value, params T[] array)
        {
            return array.Contains(value);
        }

        public static DirectoryInfo FindAncestor(this DirectoryInfo directory, string name)
        {
            var parent = directory.Parent;
            while (parent.Name != name)
            {
                parent = parent.Parent;
                if (parent == null)
                {
                    throw new Exception($"Unable to locate directory with name {name}");
                }
            }

            return parent;
        }
    }
}
