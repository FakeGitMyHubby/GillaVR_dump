namespace System.Net;

public static class WebUtility
{
	public static class File
	{
		public const string DownloadFile = null; //Field offset: 0x0
		public const string UploadFile = null; //Field offset: 0x0

	}

	private class UrlDecoder
	{
		private int _bufferSize; //Field offset: 0x10
		private int _numChars; //Field offset: 0x14
		private char[] _charBuffer; //Field offset: 0x18
		private int _numBytes; //Field offset: 0x20
		private byte[] _byteBuffer; //Field offset: 0x28
		private Encoding _encoding; //Field offset: 0x30

		internal UrlDecoder(int bufferSize, Encoding encoding) { }

		internal void AddByte(byte b) { }

		internal void AddChar(char ch) { }

		private void FlushBytes() { }

		internal string GetString() { }

	}

	private const char HIGH_SURROGATE_START = null; //Field offset: 0x0
	private const char LOW_SURROGATE_START = null; //Field offset: 0x0
	private const char LOW_SURROGATE_END = null; //Field offset: 0x0
	private const int UNICODE_PLANE00_END = null; //Field offset: 0x0
	private const int UNICODE_PLANE01_START = null; //Field offset: 0x0
	private const int UNICODE_PLANE16_END = null; //Field offset: 0x0
	private const int UnicodeReplacementChar = null; //Field offset: 0x0
	private static readonly char[] _htmlEntityEndingChars; //Field offset: 0x0
	private static UnicodeDecodingConformance _htmlDecodeConformance; //Field offset: 0x8
	private static UnicodeEncodingConformance _htmlEncodeConformance; //Field offset: 0xC

	private static UnicodeDecodingConformance HtmlDecodeConformance
	{
		 get { } //Length: 228
	}

	private static UnicodeEncodingConformance HtmlEncodeConformance
	{
		 get { } //Length: 228
	}

	private static WebUtility() { }

	private static void ConvertSmpToUtf16(uint smpChar, out char leadingSurrogate, out char trailingSurrogate) { }

	private static UnicodeDecodingConformance get_HtmlDecodeConformance() { }

	private static UnicodeEncodingConformance get_HtmlEncodeConformance() { }

	private static int GetNextUnicodeScalarValueFromUtf16Surrogate(ref char* pch, ref int charsRemaining) { }

	private static int HexToInt(char h) { }

	public static string HtmlDecode(string value) { }

	public static void HtmlDecode(string value, TextWriter output) { }

	public static string HtmlEncode(string value) { }

	public static void HtmlEncode(string value, TextWriter output) { }

	private static int IndexOfHtmlEncodingChars(string s, int startPos) { }

	private static char IntToHex(int n) { }

	private static bool IsUrlSafeChar(char ch) { }

	private static bool StringRequiresHtmlDecoding(string s) { }

	public static string UrlDecode(string encodedValue) { }

	private static byte[] UrlDecodeInternal(byte[] bytes, int offset, int count) { }

	private static string UrlDecodeInternal(string value, Encoding encoding) { }

	public static byte[] UrlDecodeToBytes(byte[] encodedValue, int offset, int count) { }

	public static string UrlEncode(string value) { }

	private static byte[] UrlEncode(byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue) { }

	private static byte[] UrlEncode(byte[] bytes, int offset, int count) { }

	public static byte[] UrlEncodeToBytes(byte[] value, int offset, int count) { }

	private static bool ValidateUrlEncodingParameters(byte[] bytes, int offset, int count) { }

}

