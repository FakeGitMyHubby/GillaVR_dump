namespace System;

internal static class DateTimeFormat
{
	internal static readonly TimeSpan NullOffset; //Field offset: 0x0
	internal static char[] allStandardFormats; //Field offset: 0x8
	internal static readonly DateTimeFormatInfo InvariantFormatInfo; //Field offset: 0x10
	internal static readonly string[] InvariantAbbreviatedMonthNames; //Field offset: 0x18
	internal static readonly string[] InvariantAbbreviatedDayNames; //Field offset: 0x20
	internal static string[] fixedNumberFormats; //Field offset: 0x28

	private static DateTimeFormat() { }

	private static void Append2DigitNumber(StringBuilder result, int val) { }

	private static string ExpandPredefinedFormat(ReadOnlySpan<char> format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset) { }

	internal static string Format(DateTime dateTime, string format, IFormatProvider provider, TimeSpan offset) { }

	internal static string Format(DateTime dateTime, string format, IFormatProvider provider) { }

	private static StringBuilder FormatCustomized(DateTime dateTime, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, TimeSpan offset, StringBuilder result) { }

	private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result) { }

	private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, ReadOnlySpan<char> format, int tokenLen, bool timeOnly, StringBuilder result) { }

	private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi) { }

	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len) { }

	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit) { }

	private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	private static StringBuilder FormatStringBuilder(DateTime dateTime, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, TimeSpan offset) { }

	internal static string GetRealFormat(ReadOnlySpan<char> format, DateTimeFormatInfo dtfi) { }

	private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits) { }

	internal static void InvalidFormatForLocal(ReadOnlySpan<char> format, DateTime dateTime) { }

	private static bool IsUseGenitiveForm(ReadOnlySpan<char> format, int index, int tokenLen, char patternToMatch) { }

	internal static int ParseNextChar(ReadOnlySpan<char> format, int pos) { }

	internal static int ParseQuoteString(ReadOnlySpan<char> format, int pos, StringBuilder result) { }

	internal static int ParseRepeatPattern(ReadOnlySpan<char> format, int pos, char patternChar) { }

	internal static bool TryFormat(DateTime dateTime, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	internal static bool TryFormat(DateTime dateTime, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider, TimeSpan offset) { }

	private static bool TryFormatO(DateTime dateTime, TimeSpan offset, Span<char> destination, out int charsWritten) { }

	private static bool TryFormatR(DateTime dateTime, TimeSpan offset, Span<char> destination, out int charsWritten) { }

	private static void WriteDigits(ulong value, Span<char> buffer) { }

	private static void WriteFourDecimalDigits(uint value, Span<char> buffer, int startingIndex = null) { }

	private static void WriteTwoDecimalDigits(uint value, Span<char> destination, int offset) { }

}

