using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal static class Extensions
    {
        public static void RemoveFirst<T>(this List<T> list, Func<T, bool> predicate)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (predicate(list[i]))
                {
                    list.RemoveAt(i);
                    break;
                }
            }
        }

        internal static byte[] GetStarDfdgCaCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.stardfdg-ca.crt");
        internal static byte[] GetLocalCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.local.pfx");
        internal static byte[] GetLocalCaCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.local-ca.crt");
        internal static byte[] GetClientCertificate() => GetResource("Star.CrossDomainTest.Infrastructure.Modernisering funktionscertifikat.pfx");

        private static byte[] GetResource(string name)
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
            using MemoryStream memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }

        public static void RemoveAll<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, Func<KeyValuePair<TKey, TValue>, bool> predicate)
        {
            TKey[] keys = dictionary.Where(predicate).Select(x => x.Key).ToArray();
            foreach (var key in keys)
            {
                dictionary.Remove(key);
            }
        }
    }
}
