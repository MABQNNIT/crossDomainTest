using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.EventHandling
{
    [DebuggerDisplay("{Key1}, {Key2}")]
    public struct JoinedKey<TKey1, TKey2>
    {
        public JoinedKey(TKey1 key1, TKey2 key2)
        {
            Key1 = key1;
            Key2 = key2;
        }

        public TKey1 Key1 { get; }
        public TKey2 Key2 { get; }
    }
}
