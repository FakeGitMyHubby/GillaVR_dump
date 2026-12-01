namespace Unity.Collections;

public static class FixedStringMethods
{

	public static FormatError Append(ref T fs, Rune rune) { }

	internal static FormatError Append(ref T8 fs, char a, char b) { }

	public static FormatError Append(ref T2 fs, string s) { }

	public static FormatError Append(ref T fs, byte* utf8Bytes, int utf8BytesLength) { }

	internal static FormatError Append(ref T9 fs, char a, char b, char c) { }

	public static FormatError Append(ref T fs, float input, char decimalSeparator = null) { }

	public static FormatError Append(ref T fs, uint input) { }

	public static FormatError Append(ref T fs, in T input) { }

	public static FormatError Append(ref T fs, int input) { }

	public static FormatError Append(ref T fs, long input) { }

	public static FormatError Append(ref T fs, Rune rune, int count) { }

	internal static FormatError Append(ref T fs, char a, char b, char c, char d, char e, char f, char g, char h) { }

	public static FormatError Append(ref U fs, char ch) { }

	public static FormatError Append(ref T fs, ulong input) { }

	public static FormatError AppendFormat(ref T3 dest, in T4 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4, in T3 arg5) { }

	public static FormatError AppendFormat(ref T7 dest, in T8 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4, in T3 arg5, in T4 arg6, in T5 arg7, in T6 arg8, in T7 arg9) { }

	public static FormatError AppendFormat(ref T5 dest, in T6 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4, in T3 arg5, in T4 arg6, in T5 arg7) { }

	public static FormatError AppendFormat(ref T4 dest, in T5 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4, in T3 arg5, in T4 arg6) { }

	public static FormatError AppendFormat(ref T2 dest, in T3 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4) { }

	public static FormatError AppendFormat(ref T6 dest, in T7 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3, in T2 arg4, in T3 arg5, in T4 arg6, in T5 arg7, in T6 arg8) { }

	public static FormatError AppendFormat(ref T0 dest, in T1 format, in T arg0, in U arg1, in T0 arg2) { }

	public static FormatError AppendFormat(ref U dest, in T0 format, in T arg0, in U arg1) { }

	public static FormatError AppendFormat(ref T dest, in T2 format, in T arg0) { }

	public static FormatError AppendFormat(ref T1 dest, in T2 format, in T arg0, in U arg1, in T0 arg2, in T1 arg3) { }

	public static FormatError AppendRawByte(ref T fs, byte a) { }

	internal static FormatError AppendScientific(ref T fs, char* source, int sourceLength, int decimalExponent, char decimalSeparator = null) { }

	internal static void CheckSubstringInRange(int strLength, int startIndex, int length) { }

	public static int CompareTo(ref T2 fs, in T other) { }

	public static int CompareTo(ref T fs, byte* bytes, int bytesLen) { }

	public static int ComputeHashCode(ref T fs) { }

	public static bool Contains(ref T fs, in T2 other) { }

	public static string ConvertToString(ref T fs) { }

	public static CopyError CopyFrom(ref T fs, string s) { }

	public static CopyError CopyFrom(ref T fs, in T2 input) { }

	public static CopyError CopyFromTruncated(ref T fs, string s) { }

	public static CopyError CopyFromTruncated(ref T fs, in T input) { }

	public static int EffectiveSizeOf(ref T fs) { }

	public static bool EndsWith(ref T fs, Rune rune) { }

	public static bool EndsWith(ref U fs, in T other) { }

	public static bool Equals(ref T2 fs, in T other) { }

	public static bool Equals(ref T fs, byte* bytes, int bytesLen) { }

	internal static bool Found(ref T fs, ref int offset, char a, char b, char c, char d, char e, char f, char g, char h) { }

	internal static bool Found(ref T fs, ref int offset, char a, char b, char c) { }

	public static int IndexOf(ref T fs, Rune rune) { }

	public static int IndexOf(ref T fs, byte* bytes, int bytesLen) { }

	public static int IndexOf(ref T fs, byte* bytes, int bytesLen, int startIndex, int distance = null) { }

	public static int IndexOf(ref T fs, in T other) { }

	public static int IndexOf(ref T fs, in T2 other, int startIndex, int distance = null) { }

	public static int LastIndexOf(ref T fs, in T2 other, int startIndex, int distance = null) { }

	public static int LastIndexOf(ref T fs, byte* bytes, int bytesLen, int startIndex, int distance = null) { }

	public static int LastIndexOf(ref T2 fs, byte* bytes, int bytesLen) { }

	public static int LastIndexOf(ref T fs, Rune rune) { }

	public static int LastIndexOf(ref T fs, in T other) { }

	public static ParseError Parse(ref T fs, ref int offset, ref uint output) { }

	public static ParseError Parse(ref T fs, ref int offset, ref int output) { }

	public static ParseError Parse(ref T fs, ref int offset, ref float output, char decimalSeparator = null) { }

	internal static bool ParseLongInternal(ref T fs, ref int offset, out long value) { }

	public static Rune Peek(ref T fs, int index) { }

	public static Rune Read(ref T2 fs, ref int index) { }

	public static bool StartsWith(ref T fs, Rune rune) { }

	public static bool StartsWith(ref T fs, in T other) { }

	public static NativeText Substring(ref NativeText str, int startIndex, int length) { }

	public static NativeText Substring(ref NativeText str, int startIndex, AllocatorHandle allocator) { }

	public static NativeText Substring(ref NativeText str, int startIndex, int length, AllocatorHandle allocator) { }

	public static T Substring(ref T str, int startIndex) { }

	public static T Substring(ref T str, int startIndex, int length) { }

	public static NativeText Substring(ref NativeText str, int startIndex) { }

	public static NativeText ToLowerAscii(ref NativeText fs, AllocatorHandle allocator) { }

	public static UnsafeText ToLowerAscii(ref UnsafeText fs, AllocatorHandle allocator) { }

	public static T ToLowerAscii(ref T fs) { }

	public static T ToUpperAscii(ref T fs) { }

	public static NativeText ToUpperAscii(ref NativeText fs, AllocatorHandle allocator) { }

	public static UnsafeText ToUpperAscii(ref UnsafeText fs, AllocatorHandle allocator) { }

	public static NativeText Trim(ref NativeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	public static UnsafeText Trim(ref UnsafeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	public static T Trim(ref T fs, ReadOnlySpan<Rune> trimRunes) { }

	public static NativeText Trim(ref NativeText fs, AllocatorHandle allocator) { }

	public static UnsafeText Trim(ref UnsafeText fs, AllocatorHandle allocator) { }

	public static T Trim(ref T fs) { }

	public static UnsafeText TrimEnd(ref UnsafeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	public static T TrimEnd(ref T fs, ReadOnlySpan<Rune> trimRunes) { }

	public static NativeText TrimEnd(ref NativeText fs, AllocatorHandle allocator) { }

	public static T TrimEnd(ref T fs) { }

	public static NativeText TrimEnd(ref NativeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	public static UnsafeText TrimEnd(ref UnsafeText fs, AllocatorHandle allocator) { }

	internal static int TrimEndIndex(ref T fs) { }

	internal static int TrimEndIndex(ref T fs, ReadOnlySpan<Rune> trimRunes) { }

	public static UnsafeText TrimStart(ref UnsafeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	public static T TrimStart(ref T fs, ReadOnlySpan<Rune> trimRunes) { }

	public static NativeText TrimStart(ref NativeText fs, AllocatorHandle allocator) { }

	public static UnsafeText TrimStart(ref UnsafeText fs, AllocatorHandle allocator) { }

	public static T TrimStart(ref T fs) { }

	public static NativeText TrimStart(ref NativeText fs, AllocatorHandle allocator, ReadOnlySpan<Rune> trimRunes) { }

	internal static int TrimStartIndex(ref U fs, ReadOnlySpan<Rune> trimRunes) { }

	internal static int TrimStartIndex(ref T fs) { }

	public static FormatError Write(ref T fs, ref int index, Rune rune) { }

}

