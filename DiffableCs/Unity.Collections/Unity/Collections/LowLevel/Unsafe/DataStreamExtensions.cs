namespace Unity.Collections.LowLevel.Unsafe;

public static class DataStreamExtensions
{

	public static DataStreamWriter Create(byte* data, int length) { }

	public static void* GetUnsafeReadOnlyPtr(ref DataStreamReader reader) { }

	public static void ReadBytesUnsafe(ref DataStreamReader reader, byte* data, int length) { }

	public static ushort ReadFixedStringUnsafe(ref DataStreamReader reader, byte* data, int maxLength) { }

	public static ushort ReadPackedFixedStringDeltaUnsafe(ref DataStreamReader reader, byte* data, int maxLength, byte* baseData, ushort baseLength, StreamCompressionModel model) { }

	public static bool WriteBytesUnsafe(ref DataStreamWriter writer, byte* data, int bytes) { }

}

