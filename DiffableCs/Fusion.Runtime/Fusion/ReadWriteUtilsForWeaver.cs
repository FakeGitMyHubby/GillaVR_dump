namespace Fusion;

public static class ReadWriteUtilsForWeaver
{
	private const float ACCURACY = null; //Field offset: 0x0
	private const int STRING_LENGTH_INDEX = null; //Field offset: 0x0
	private const int STRING_HASHCODE_INDEX = null; //Field offset: 0x0
	private const int STRING_DATA_INDEX = null; //Field offset: 0x0
	private const int STRING_NOHASHCODE_DATA_INDEX = null; //Field offset: 0x0

	public static int GetByteArrayHashCode(byte* ptr, int length) { }

	public static int GetByteCountUtf8NoHash(string value) { }

	public static int GetStringHashCode(string value, int maxLength) { }

	public static int GetWordCountString(int capacity, bool withCaching) { }

	public static bool ReadBoolean(int* data) { }

	public static int ReadStringUtf32NoHash(int* ptr, int maxLength, out string result) { }

	public static int ReadStringUtf32NoHash(ReadOnlySpan<int> ptr, out string result) { }

	public static int ReadStringUtf32WithHash(ReadOnlySpan<int> ptr, ref string cache) { }

	public static int ReadStringUtf32WithHash(int* ptr, int maxLength, ref string cache) { }

	public static int ReadStringUtf8NoHash(void* source, out string result) { }

	public static int VerifyRawNetworkUnwrap(int actual, int maxBytes) { }

	public static int VerifyRawNetworkWrap(int actual, int maxBytes) { }

	public static void WriteBoolean(int* data, bool value) { }

	public static int WriteStringUtf32NoHash(int* ptr, int maxLength, string value) { }

	public static int WriteStringUtf32NoHash(Span<int> ptr, string value) { }

	public static int WriteStringUtf32WithHash(Span<int> ptr, string value, ref string cache) { }

	public static int WriteStringUtf32WithHash(int* ptr, int maxLength, string value, ref string cache) { }

	public static int WriteStringUtf8NoHash(void* destination, string str) { }

}

