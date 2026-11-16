using System;
using System.Text.Json;

namespace Harbour.Data
{
    // JSON replaces BinaryFormatter, which was removed in .NET 9.
    // Rows archived before this change hold BinaryFormatter payloads and must be converted while still on .NET 8.
    public static class SnapshotSerializer
    {
        public static byte[] Serialize(QuoteSnapshot snapshot)
        {
            return JsonSerializer.SerializeToUtf8Bytes(snapshot);
        }

        public static QuoteSnapshot Deserialize(byte[] payload)
        {
            if (payload == null || payload.Length == 0 || payload[0] != (byte)'{')
                throw new NotSupportedException("Snapshot payload is not JSON. BinaryFormatter archives must be converted on .NET 8 before upgrading.");
            return JsonSerializer.Deserialize<QuoteSnapshot>(payload);
        }
    }
}
