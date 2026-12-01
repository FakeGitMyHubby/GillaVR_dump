namespace System;

public struct char : T, Func<MaterialDefinition, MaterialDefinition, bool>, T, Func<NetworkRunner, SceneRef, NetworkSceneAsyncOp>
{
	private static readonly byte[] s_categoryForLatin1; //Field offset: 0x0
	private readonly char m_value; //Field offset: 0x0

	private static char() { }

	internal static bool CheckLetter(UnicodeCategory uc) { }

	internal static bool CheckLetterOrDigit(UnicodeCategory uc) { }

	internal static bool CheckNumber(UnicodeCategory uc) { }

	internal static bool CheckPunctuation(UnicodeCategory uc) { }

	internal static bool CheckSeparator(UnicodeCategory uc) { }

	internal static bool CheckSymbol(UnicodeCategory uc) { }

	public int CompareTo(object value) { }

	public int CompareTo(char value) { }

	public static string ConvertFromUtf32(int utf32) { }

	public static int ConvertToUtf32(char highSurrogate, char lowSurrogate) { }

	public override bool Equals(object obj) { }

	public bool Equals(char obj) { }

	public override int GetHashCode() { }

	private static UnicodeCategory GetLatin1UnicodeCategory(char ch) { }

	public TypeCode GetTypeCode() { }

	public static UnicodeCategory GetUnicodeCategory(char c) { }

	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	private static bool IsAscii(char ch) { }

	public static bool IsControl(char c) { }

	public static bool IsDigit(char c) { }

	public static bool IsHighSurrogate(char c) { }

	public static bool IsHighSurrogate(string s, int index) { }

	private static bool IsLatin1(char ch) { }

	public static bool IsLetter(char c) { }

	public static bool IsLetterOrDigit(char c) { }

	public static bool IsLower(char c) { }

	public static bool IsLowSurrogate(char c) { }

	public static bool IsNumber(string s, int index) { }

	public static bool IsNumber(char c) { }

	public static bool IsPunctuation(char c) { }

	public static bool IsSeparator(char c) { }

	private static bool IsSeparatorLatin1(char c) { }

	public static bool IsSurrogate(char c) { }

	public static bool IsSurrogate(string s, int index) { }

	public static bool IsSurrogatePair(char highSurrogate, char lowSurrogate) { }

	public static bool IsSymbol(char c) { }

	public static bool IsUpper(char c) { }

	public static bool IsWhiteSpace(string s, int index) { }

	public static bool IsWhiteSpace(char c) { }

	private static bool IsWhiteSpaceLatin1(char c) { }

	public static char Parse(string s) { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	public static char ToLower(char c) { }

	public static char ToLower(char c, CultureInfo culture) { }

	public static char ToLowerInvariant(char c) { }

	public static string ToString(char c) { }

	public string ToString(IFormatProvider provider) { }

	public override string ToString() { }

	public static char ToUpper(char c) { }

	public static char ToUpper(char c, CultureInfo culture) { }

	public static char ToUpperInvariant(char c) { }

	public static bool TryParse(string s, out char result) { }

}

