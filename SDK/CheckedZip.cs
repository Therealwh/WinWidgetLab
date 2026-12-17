using System.IO.Compression;
using static System.Buffers.Binary.BinaryPrimitives;

namespace WinWidgetLab.Sdk;

// Narrow ZIP32 profile. Bound all offsets and entry counts before allocating or inflating.
internal static class CheckedZip
{
    private static void Require(bool valid)
    {
        if (!valid) throw new InvalidDataException("Invalid or unsupported .wwl ZIP structure.");
    }

    internal static (byte[] Json, byte[]? Module) Read(byte[] bytes)
    {
        int U16(int at) => ReadUInt16LittleEndian(bytes.AsSpan(at));
        uint U32(int at) => ReadUInt32LittleEndian(bytes.AsSpan(at));

        // One disk, no ZIP64, archive comment, prefix or trailing data.
        int end = bytes.Length - 22;
        Require(end >= 0 && U32(end) == 0x06054b50 && U32(end + 4) == 0 && U16(end + 20) == 0);
        int count = U16(end + 10);
        int central = (int)U32(end + 16);
        Require(count is 1 or 2 && U16(end + 8) == count && central >= 0 && central <= end && U32(end + 12) == end - central);

        int local = 0, cursor = central;
        byte[]? json = null, module = null;
        for (int i = 0; i < count; i++)
        {
            Require(cursor <= end - 46 && U32(cursor) == 0x02014b50 && U16(cursor + 34) == 0);
            int flags = U16(cursor + 8), method = U16(cursor + 10);
            int packed = (int)U32(cursor + 20), size = (int)U32(cursor + 24);
            int nameLength = U16(cursor + 28);
            uint attributes = U32(cursor + 38);
            Require((attributes & 0x410) == 0 && (attributes >> 28) is 0 or 8);
            Require(method is 0 or 8 && (flags & ~0x806) == 0 && (method != 0 || packed == size));
            Require(U16(cursor + 30) == 0 && U16(cursor + 32) == 0 && cursor + 46 + nameLength <= end);
            var name = bytes.AsSpan(cursor + 46, nameLength);
            bool manifest = name.SequenceEqual("manifest.json"u8);
            Require(manifest ? json == null : module == null && name.SequenceEqual("GlassDeskModule.dll"u8));
            Require(size > 0 && size <= (manifest ? Wwl.MaxManifest : Wwl.MaxModule));

            // Require contiguous local entries in directory order. The common fields from
            // version-needed through extra-length include flags, timestamp, CRC and both sizes.
            int data = local + 30 + nameLength;
            Require(U32(cursor + 42) == local && data <= central && U32(local) == 0x04034b50);
            Require(bytes.AsSpan(local + 4, 26).SequenceEqual(bytes.AsSpan(cursor + 6, 26)));
            Require(bytes.AsSpan(local + 30, nameLength).SequenceEqual(name) && packed > 0 && packed <= central - data);

            var result = new byte[size];
            if (method == 0) bytes.AsSpan(data, size).CopyTo(result);
            else
            {
                using var stream = new DeflateInput(bytes, data, packed);
                using var inflater = new DeflateStream(stream, CompressionMode.Decompress);
                try { inflater.ReadExactly(result); }
                catch (EndOfStreamException ex) { throw new InvalidDataException("Truncated ZIP entry.", ex); }
                Require(inflater.ReadByte() == -1 && stream.Position == packed);
            }
            if (Crc32(result) != U32(cursor + 16)) throw new InvalidDataException("ZIP CRC-32 mismatch.");
            if (manifest) json = result;
            else module = result;
            local = data + packed;
            cursor += 46 + nameLength;
        }
        Require(cursor == end && local == central);
        return (json ?? throw new InvalidDataException("Missing manifest.json."), module);
    }

    // DeflateStream may read ahead and treats an early EOF as success on .NET 8.
    // Deliver the final byte separately so Position reveals any unused suffix.
    private sealed class DeflateInput(byte[] bytes, int offset, int length) : MemoryStream(bytes, offset, length, false)
    {
        public override int Read(byte[] buffer, int start, int count)
        {
            int remaining = (int)(Length - Position);
            if (remaining == 0) throw new InvalidDataException("Missing end of DEFLATE stream.");
            return base.Read(buffer, start, Math.Min(count, Math.Max(1, remaining - 1)));
        }
    }

    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(index =>
    {
        uint value = (uint)index;
        for (int bit = 0; bit < 8; bit++) value = (value >> 1) ^ ((value & 1) == 0 ? 0 : 0xEDB88320u);
        return value;
    }).ToArray();

    private static uint Crc32(byte[] data)
    {
        uint crc = uint.MaxValue;
        foreach (byte b in data) crc = CrcTable[(byte)(crc ^ b)] ^ (crc >> 8);
        return ~crc;
    }
}
