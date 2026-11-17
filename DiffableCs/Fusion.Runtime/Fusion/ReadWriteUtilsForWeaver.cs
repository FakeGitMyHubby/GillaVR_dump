namespace Fusion;

public static class ReadWriteUtilsForWeaver
{
	private const float ACCURACY = null; //Field offset: 0x0
	private const int STRING_LENGTH_INDEX = null; //Field offset: 0x0
	private const int STRING_HASHCODE_INDEX = null; //Field offset: 0x0
	private const int STRING_DATA_INDEX = null; //Field offset: 0x0
	private const int STRING_NOHASHCODE_DATA_INDEX = null; //Field offset: 0x0

	[Preserve]
	public static int GetByteArrayHashCode(byte* ptr, int length) { }

	[Preserve]
	public static int GetByteCountUtf8NoHash(string value) { }

	[Preserve]
	public static int GetStringHashCode(string value, int maxLength) { }

	[Preserve]
	public static int GetWordCountString(int capacity, bool withCaching) { }

	[Preserve]
	public static bool ReadBoolean(int* data) { }

	[Preserve]
	public static int ReadStringUtf32NoHash(int* ptr, int maxLength, out string result) { }

	[Preserve]
	public static int ReadStringUtf32NoHash(ReadOnlySpan<int> ptr, out string result) { }

	[Preserve]
	public static int ReadStringUtf32WithHash(ReadOnlySpan<int> ptr, ref string cache) { }

	[Preserve]
	public static int ReadStringUtf32WithHash(int* ptr, int maxLength, ref string cache) { }

	[Preserve]
	public static int ReadStringUtf8NoHash(void* source, out string result) { }

	[Preserve]
	public static int VerifyRawNetworkUnwrap(int actual, int maxBytes) { }

	[Preserve]
	public static int VerifyRawNetworkWrap(int actual, int maxBytes) { }

	[Preserve]
	public static void WriteBoolean(int* data, bool value) { }

	[Preserve]
	public static int WriteStringUtf32NoHash(int* ptr, int maxLength, string value) { }

	[Preserve]
	public static int WriteStringUtf32NoHash(Span<int> ptr, string value) { }

	[Preserve]
	public static int WriteStringUtf32WithHash(Span<int> ptr, string value, ref string cache) { }

	[Preserve]
	public static int WriteStringUtf32WithHash(int* ptr, int maxLength, string value, ref string cache) { }

	[Preserve]
	public static int WriteStringUtf8NoHash(void* destination, string str) { }

}

