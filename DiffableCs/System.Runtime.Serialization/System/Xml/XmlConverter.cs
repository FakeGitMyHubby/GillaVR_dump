namespace System.Xml;

internal static class XmlConverter
{
	private static char[] whiteSpaceChars; //Field offset: 0x0
	private static UTF8Encoding utf8Encoding; //Field offset: 0x8
	private static UnicodeEncoding unicodeEncoding; //Field offset: 0x10
	private static Base64Encoding base64Encoding; //Field offset: 0x18

	public static Base64Encoding Base64Encoding
	{
		 get { } //Length: 196
	}

	private static UnicodeEncoding UnicodeEncoding
	{
		 get { } //Length: 208
	}

	private static UTF8Encoding UTF8Encoding
	{
		 get { } //Length: 204
	}

	private static XmlConverter() { }

	public static Base64Encoding get_Base64Encoding() { }

	private static UnicodeEncoding get_UnicodeEncoding() { }

	private static UTF8Encoding get_UTF8Encoding() { }

	private static bool IsNegativeZero(double value) { }

	private static bool IsNegativeZero(float value) { }

	public static bool IsWhitespace(string s) { }

	public static bool IsWhitespace(char ch) { }

	public static string StripWhitespace(string s) { }

	private static int ToAsciiChars(string s, byte[] buffer, int offset) { }

	public static bool ToBoolean(string value) { }

	public static bool ToBoolean(byte[] buffer, int offset, int count) { }

	public static byte[] ToBytes(string value) { }

	public static int ToChars(decimal value, byte[] buffer, int offset) { }

	public static int ToChars(ulong value, byte[] buffer, int offset) { }

	public static int ToChars(byte[] buffer, int offset, int count, char[] chars, int charOffset) { }

	public static int ToChars(DateTime value, byte[] chars, int offset) { }

	public static int ToChars(double value, byte[] buffer, int offset) { }

	public static int ToChars(long value, byte[] chars, int offset) { }

	public static int ToChars(int value, byte[] chars, int offset) { }

	public static int ToChars(bool value, byte[] buffer, int offset) { }

	public static int ToChars(float value, byte[] buffer, int offset) { }

	private static int ToCharsD2(int value, byte[] chars, int offset) { }

	private static int ToCharsD4(int value, byte[] chars, int offset) { }

	private static int ToCharsD7(int value, byte[] chars, int offset) { }

	public static int ToCharsR(long value, byte[] chars, int offset) { }

	public static int ToCharsR(int value, byte[] chars, int offset) { }

	public static DateTime ToDateTime(string value) { }

	public static DateTime ToDateTime(long value) { }

	public static DateTime ToDateTime(byte[] buffer, int offset, int count) { }

	public static decimal ToDecimal(byte[] buffer, int offset, int count) { }

	public static decimal ToDecimal(string value) { }

	public static double ToDouble(byte[] buffer, int offset, int count) { }

	public static double ToDouble(string value) { }

	public static Guid ToGuid(byte[] buffer, int offset, int count) { }

	public static Guid ToGuid(string value) { }

	private static int ToInfinity(bool isNegative, byte[] buffer, int offset) { }

	public static int ToInt32(byte[] buffer, int offset, int count) { }

	public static int ToInt32(string value) { }

	private static int ToInt32D2(byte[] chars, int offset) { }

	private static int ToInt32D4(byte[] chars, int offset, int count) { }

	private static int ToInt32D7(byte[] chars, int offset, int count) { }

	public static long ToInt64(byte[] buffer, int offset, int count) { }

	public static long ToInt64(string value) { }

	public static float ToSingle(byte[] buffer, int offset, int count) { }

	public static float ToSingle(string value) { }

	public static string ToString(UniqueId value) { }

	public static string ToString(float value) { }

	public static string ToString(byte[] buffer, int offset, int count) { }

	public static string ToString(bool value) { }

	public static string ToString(int value) { }

	public static string ToString(long value) { }

	public static string ToString(double value) { }

	public static string ToString(decimal value) { }

	public static string ToString(Guid value) { }

	public static string ToString(TimeSpan value) { }

	public static string ToString(DateTime value) { }

	private static string ToString(object value) { }

	public static string ToString(object[] objects) { }

	public static string ToString(ulong value) { }

	public static string ToStringUnicode(byte[] buffer, int offset, int count) { }

	public static TimeSpan ToTimeSpan(string value) { }

	public static TimeSpan ToTimeSpan(byte[] buffer, int offset, int count) { }

	public static ulong ToUInt64(byte[] buffer, int offset, int count) { }

	public static ulong ToUInt64(string value) { }

	public static UniqueId ToUniqueId(string value) { }

	public static UniqueId ToUniqueId(byte[] buffer, int offset, int count) { }

	private static int ToZero(bool isNegative, byte[] buffer, int offset) { }

	private static string Trim(string s) { }

	private static bool TryParseDateTime(byte[] chars, int offset, int count, out DateTime result) { }

	private static bool TryParseDouble(byte[] chars, int offset, int count, out double result) { }

	private static bool TryParseInt32(byte[] chars, int offset, int count, out int result) { }

	private static bool TryParseInt64(byte[] chars, int offset, int count, out long result) { }

	private static bool TryParseSingle(byte[] chars, int offset, int count, out float result) { }

}

