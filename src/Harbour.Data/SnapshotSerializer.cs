using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Harbour.Data
{
    public static class SnapshotSerializer
    {
#pragma warning disable SYSLIB0011
        public static byte[] Serialize(QuoteSnapshot snapshot)
        {
            using (var ms = new MemoryStream())
            {
                new BinaryFormatter().Serialize(ms, snapshot);
                return ms.ToArray();
            }
        }

        public static QuoteSnapshot Deserialize(byte[] payload)
        {
            using (var ms = new MemoryStream(payload))
            {
                return (QuoteSnapshot)new BinaryFormatter().Deserialize(ms);
            }
        }
#pragma warning restore SYSLIB0011
    }
}
