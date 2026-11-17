namespace System.Globalization;

internal class HebrewNumber
{
	private enum FoundDatePattern : int
	{
		None = null,
		FoundYearPatternFlag = null,
		FoundMonthPatternFlag = null,
		FoundDayPatternFlag = null,
		FoundYMDPatternFlag = null,
	}

	private enum HebrewToken : short
	{
		Invalid = null,
		Digit400 = null,
		Digit200_300 = null,
		Digit100 = null,
		Digit10 = null,
		Digit1 = null,
		Digit6_7 = null,
		Digit7 = null,
		Digit9 = null,
		SingleQuote = null,
		DoubleQuote = null,
	}

	private struct HebrewValue
	{
		internal HebrewToken token; //Field offset: 0x0
		internal short value; //Field offset: 0x2

		internal HebrewValue(HebrewToken token, short value) { }

	}

	private static readonly HebrewValue[] s_hebrewValues; //Field offset: 0x0
	private static char s_maxHebrewNumberCh; //Field offset: 0x8
	private static readonly HS[] s_numberPasingState; //Field offset: 0x10

	private static HebrewNumber() { }

	internal static bool IsDigit(char ch) { }

	internal static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context) { }

	internal static string ToString(int Number) { }

}

