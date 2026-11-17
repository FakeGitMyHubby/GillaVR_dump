namespace System.Globalization;

internal static class TimeSpanFormat
{
	internal enum HS : sbyte
	{
		_err = null,
		Start = null,
		S400 = null,
		S400_400 = null,
		S400_X00 = null,
		S400_X0 = null,
		X00_DQ = null,
		S400_X00_X0 = null,
		X0_DQ = null,
		X = null,
		X0 = null,
		X00 = null,
		S400_DQ = null,
		S400_400_DQ = null,
		S400_400_100 = null,
		S9 = null,
		X00_S9 = null,
		S9_DQ = null,
		END = null,
	}

	internal enum Pattern : int
	{
		None = null,
		Minimum = null,
		Full = null,
	}

	internal static readonly FormatLiterals PositiveInvariantFormatLiterals; //Field offset: 0x0
	internal static readonly FormatLiterals NegativeInvariantFormatLiterals; //Field offset: 0x28

	private static TimeSpanFormat() { }

	private static void AppendNonNegativeInt32(StringBuilder sb, int n, int digits) { }

	internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider) { }

	private static StringBuilder FormatCustomized(TimeSpan value, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, StringBuilder result) { }

	private static StringBuilder FormatStandard(TimeSpan value, bool isInvariant, ReadOnlySpan<char> format, Pattern pattern) { }

	private static StringBuilder FormatToBuilder(TimeSpan value, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

	internal static bool TryFormat(TimeSpan value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

}

