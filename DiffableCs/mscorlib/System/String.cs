namespace System;

public sealed class string : Func<BackgroundSize, BackgroundSize, bool>, T, Func<BackgroundSize, BackgroundSize, bool>, T, Func<BackgroundSize, BackgroundSize, bool>, T, Func<byte, int, LocalVoice>
{
	private sealed class Kernel
	{

		public static BigInteger AddSameSign(BigInteger bi1, BigInteger bi2) { }

		public static Sign Compare(BigInteger bi1, BigInteger bi2) { }

		public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

		public static uint DwordMod(BigInteger n, uint d) { }

		public static BigInteger LeftShift(BigInteger bi, int n) { }

		public static void MinusEq(BigInteger big, BigInteger small) { }

		public static uint modInverse(BigInteger bi, uint modulus) { }

		public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }

		public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

		public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset) { }

		public static BigInteger MultiplyByDword(BigInteger n, uint f) { }

		public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod) { }

		public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

		public static BigInteger RightShift(BigInteger bi, int n) { }

		public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

		public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	}

	private enum TrimType : int
	{
		Head = null,
		Tail = null,
		Both = null,
	}

	private const int StackallocIntBufferSizeLimit = null; //Field offset: 0x0
	private const int PROBABILISTICMAP_BLOCK_INDEX_MASK = null; //Field offset: 0x0
	private const int PROBABILISTICMAP_BLOCK_INDEX_SHIFT = null; //Field offset: 0x0
	private const int PROBABILISTICMAP_SIZE = null; //Field offset: 0x0
	public static readonly string Empty; //Field offset: 0x0
	private int _stringLength; //Field offset: 0x10
	private char _firstChar; //Field offset: 0x14

	public char Chars
	{
		 get { } //Length: 60
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public string(ReadOnlySpan<char> value) { }

	public string(char[] value) { }

	public string(char[] value, int startIndex, int length) { }

	public string(char* value, int startIndex, int length) { }

	public string(sbyte* value, int startIndex, int length) { }

	public string(sbyte* value, int startIndex, int length, Encoding enc) { }

	public string(char c, int count) { }

	private static bool ArrayContains(char searchChar, char[] anyOf) { }

	internal static void bzero(byte* dest, int len) { }

	internal static void bzero_aligned_1(byte* dest, int len) { }

	internal static void bzero_aligned_2(byte* dest, int len) { }

	internal static void bzero_aligned_4(byte* dest, int len) { }

	internal static void bzero_aligned_8(byte* dest, int len) { }

	internal static void CheckStringComparison(StringComparison comparisonType) { }

	public object Clone() { }

	public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType) { }

	public static int Compare(string strA, int indexA, string strB, int indexB, int length, bool ignoreCase) { }

	public static int Compare(string strA, int indexA, string strB, int indexB, int length) { }

	public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture) { }

	public static int Compare(string strA, string strB, CultureInfo culture, CompareOptions options) { }

	public static int Compare(string strA, string strB, StringComparison comparisonType) { }

	public static int Compare(string strA, string strB, bool ignoreCase) { }

	public static int Compare(string strA, string strB) { }

	internal static int CompareOrdinal(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB) { }

	public static int CompareOrdinal(string strA, string strB) { }

	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length) { }

	private static int CompareOrdinalHelper(string strA, string strB) { }

	private static int CompareOrdinalHelper(string strA, int indexA, int countA, string strB, int indexB, int countB) { }

	public int CompareTo(string strB) { }

	public int CompareTo(object value) { }

	public static string Concat(string str0, string str1) { }

	public static string Concat(object arg0, object arg1, object arg2) { }

	public static string Concat(IEnumerable<string> values) { }

	public static string Concat(string str0, string str1, string str2) { }

	public static string Concat(string str0, string str1, string str2, string str3) { }

	public static string Concat(string[] values) { }

	public bool Contains(char value) { }

	public bool Contains(string value, StringComparison comparisonType) { }

	public bool Contains(string value) { }

	public static string Copy(string str) { }

	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count) { }

	public static string Create(int length, T5 state, SpanAction<char, T5> action) { }

	internal static string CreateFromChar(char c) { }

	private string CreateString(char[] val, int startIndex, int length) { }

	private string CreateString(sbyte* value, int startIndex, int length) { }

	private string CreateString(sbyte* value, int startIndex, int length, Encoding enc) { }

	private string CreateString(char[] val) { }

	private string CreateString(char c, int count) { }

	private string CreateString(ReadOnlySpan<char> value) { }

	private string CreateString(char* value, int startIndex, int length) { }

	private static string CreateStringForSByteConstructor(byte* pb, int numBytes) { }

	internal static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding) { }

	private string CreateTrimmedString(int start, int end) { }

	private static string Ctor(ReadOnlySpan<char> value) { }

	private static string Ctor(char c, int count) { }

	private static string Ctor(sbyte* value, int startIndex, int length, Encoding enc) { }

	private static string Ctor(sbyte* value, int startIndex, int length) { }

	private static string Ctor(char* ptr, int startIndex, int length) { }

	private static string Ctor(char[] value, int startIndex, int length) { }

	private static string Ctor(char[] value) { }

	public bool EndsWith(string value) { }

	public bool EndsWith(string value, StringComparison comparisonType) { }

	public bool EndsWith(char value) { }

	public override bool Equals(object obj) { }

	public bool Equals(string value) { }

	public bool Equals(string value, StringComparison comparisonType) { }

	public static bool Equals(string a, string b) { }

	public static bool Equals(string a, string b, StringComparison comparisonType) { }

	private static bool EqualsHelper(string strA, string strB) { }

	internal static string FastAllocateString(int length) { }

	private static void FillStringChecked(string dest, int destPos, string src) { }

	public static string Format(string format, object arg0, object arg1) { }

	public static string Format(string format, object arg0, object arg1, object arg2) { }

	public static string Format(string format, object[] args) { }

	public static string Format(IFormatProvider provider, string format, object arg0) { }

	public static string Format(IFormatProvider provider, string format, object arg0, object arg1) { }

	public static string Format(IFormatProvider provider, string format, object[] args) { }

	public static string Format(string format, object arg0) { }

	public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2) { }

	private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	public char get_Chars(int index) { }

	public int get_Length() { }

	public override int GetHashCode() { }

	internal int GetLegacyNonRandomizedHashCode() { }

	internal char GetRawStringData() { }

	public TypeCode GetTypeCode() { }

	public int IndexOf(char value, int startIndex) { }

	public int IndexOf(char value) { }

	public int IndexOf(char value, StringComparison comparisonType) { }

	public int IndexOf(string value, int startIndex) { }

	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	public int IndexOf(string value, int startIndex, StringComparison comparisonType) { }

	public int IndexOf(char value, int startIndex, int count) { }

	public int IndexOf(string value) { }

	public int IndexOf(string value, StringComparison comparisonType) { }

	public int IndexOfAny(char[] anyOf, int startIndex) { }

	public int IndexOfAny(char[] anyOf, int startIndex, int count) { }

	private int IndexOfAny(char value1, char value2, int startIndex, int count) { }

	private int IndexOfAny(char value1, char value2, char value3, int startIndex, int count) { }

	public int IndexOfAny(char[] anyOf) { }

	private int IndexOfCharArray(char[] anyOf, int startIndex, int count) { }

	internal int IndexOfUnchecked(string value, int startIndex, int count) { }

	internal int IndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	private static void InitializeProbabilisticMap(uint* charMap, ReadOnlySpan<char> anyOf) { }

	public string Insert(int startIndex, string value) { }

	public static string Intern(string str) { }

	private static string InternalIntern(string str) { }

	private string InternalSubString(int startIndex, int length) { }

	private static bool IsCharBitSet(uint* charMap, byte value) { }

	public static bool IsNullOrEmpty(string value) { }

	public static bool IsNullOrWhiteSpace(string value) { }

	public static string Join(string separator, string[] value, int startIndex, int count) { }

	public static string Join(string separator, IEnumerable<string> values) { }

	public static string Join(string separator, IEnumerable<TState> values) { }

	public static string Join(string separator, string[] value) { }

	public static string Join(char separator, IEnumerable<T> values) { }

	private static string JoinCore(char* separator, int separatorLength, IEnumerable<T> values) { }

	private static string JoinCore(char* separator, int separatorLength, string[] value, int startIndex, int count) { }

	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	public int LastIndexOf(string value, int startIndex, StringComparison comparisonType) { }

	public int LastIndexOf(char value, int startIndex) { }

	public int LastIndexOf(string value, StringComparison comparisonType) { }

	public int LastIndexOf(string value) { }

	public int LastIndexOf(char value) { }

	public int LastIndexOf(char value, int startIndex, int count) { }

	public int LastIndexOfAny(char[] anyOf) { }

	public int LastIndexOfAny(char[] anyOf, int startIndex) { }

	public int LastIndexOfAny(char[] anyOf, int startIndex, int count) { }

	private int LastIndexOfCharArray(char[] anyOf, int startIndex, int count) { }

	internal int LastIndexOfUnchecked(string value, int startIndex, int count) { }

	internal int LastIndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	private void MakeSeparatorList(string[] separators, ref ValueListBuilder<int> sepListBuilder, ref ValueListBuilder<int> lengthListBuilder) { }

	private void MakeSeparatorList(ReadOnlySpan<char> separators, ref ValueListBuilder<int> sepListBuilder) { }

	private void MakeSeparatorList(string separator, ref ValueListBuilder<int> sepListBuilder) { }

	private static void memcpy(byte* dest, byte* src, int size) { }

	internal static void memcpy_aligned_1(byte* dest, byte* src, int size) { }

	internal static void memcpy_aligned_2(byte* dest, byte* src, int size) { }

	internal static void memcpy_aligned_4(byte* dest, byte* src, int size) { }

	internal static void memcpy_aligned_8(byte* dest, byte* src, int size) { }

	private static void memset(byte* dest, int val, int len) { }

	public string Normalize(NormalizationForm normalizationForm) { }

	public static bool op_Equality(string a, string b) { }

	public static ReadOnlySpan<char> op_Implicit(string value) { }

	public static bool op_Inequality(string a, string b) { }

	public string PadLeft(int totalWidth, char paddingChar) { }

	public string PadRight(int totalWidth, char paddingChar) { }

	public string Remove(int startIndex, int count) { }

	public string Remove(int startIndex) { }

	public string Replace(string oldValue, string newValue, StringComparison comparisonType) { }

	public string Replace(char oldChar, char newChar) { }

	public string Replace(string oldValue, string newValue) { }

	private string ReplaceCore(string oldValue, string newValue, CultureInfo culture, CompareOptions options) { }

	private string ReplaceHelper(int oldValueLength, string newValue, ReadOnlySpan<int> indices) { }

	private static void SetCharBit(uint* charMap, byte value) { }

	public string[] Split(char separator, StringSplitOptions options = null) { }

	public string[] Split(string[] separator, StringSplitOptions options) { }

	public string[] Split(char[] separator) { }

	public string[] Split(char[] separator, int count) { }

	public string[] Split(char[] separator, StringSplitOptions options) { }

	private string[] SplitInternal(string separator, int count, StringSplitOptions options) { }

	private string[] SplitInternal(ReadOnlySpan<char> separators, int count, StringSplitOptions options) { }

	private string[] SplitInternal(string separator, string[] separators, int count, StringSplitOptions options) { }

	private string[] SplitKeepEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count) { }

	private string[] SplitOmitEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count) { }

	public bool StartsWith(string value, StringComparison comparisonType) { }

	public bool StartsWith(string value) { }

	internal bool StartsWithOrdinalUnchecked(string value) { }

	public string Substring(int startIndex) { }

	public string Substring(int startIndex, int length) { }

	private IEnumerator<char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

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

	public char[] ToCharArray() { }

	public string ToLower(CultureInfo culture) { }

	public string ToLower() { }

	public string ToLowerInvariant() { }

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public string ToUpper(CultureInfo culture) { }

	public string ToUpper() { }

	public string ToUpperInvariant() { }

	public string Trim() { }

	public string Trim(char[] trimChars) { }

	public string Trim(char trimChar) { }

	public string TrimEnd() { }

	public string TrimEnd(char trimChar) { }

	public string TrimEnd(char[] trimChars) { }

	private string TrimHelper(char* trimChars, int trimCharsLength, TrimType trimType) { }

	public string TrimStart() { }

	public string TrimStart(char trimChar) { }

	public string TrimStart(char[] trimChars) { }

	private string TrimWhiteSpaceHelper(TrimType trimType) { }

	internal static int wcslen(char* ptr) { }

	internal static void wstrcpy(char* dmem, char* smem, int charCount) { }

}

