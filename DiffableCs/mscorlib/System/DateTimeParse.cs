namespace System;

internal static class DateTimeParse
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"value", "startIndex", "length"})]
		public static SpanAction<char, ValueTuple<byte[], int, int>> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ToString>b__38_0(Span<char> dst, ValueTuple<byte[], int, int> state) { }

	}

	internal enum DS : int
	{
		BEGIN = null,
		N = null,
		NN = null,
		D_Nd = null,
		D_NN = null,
		D_NNd = null,
		D_M = null,
		D_MN = null,
		D_NM = null,
		D_MNd = null,
		D_NDS = null,
		D_Y = null,
		D_YN = null,
		D_YNd = null,
		D_YM = null,
		D_YMd = null,
		D_S = null,
		T_S = null,
		T_Nt = null,
		T_NNt = null,
		ERROR = null,
		DX_NN = null,
		DX_NNN = null,
		DX_MN = null,
		DX_NM = null,
		DX_MNN = null,
		DX_DS = null,
		DX_DSN = null,
		DX_NDS = null,
		DX_NNDS = null,
		DX_YNN = null,
		DX_YMN = null,
		DX_YN = null,
		DX_YM = null,
		TX_N = null,
		TX_NN = null,
		TX_NNN = null,
		TX_TS = null,
		DX_NNY = null,
	}

	internal enum DTT : int
	{
		End = null,
		NumEnd = null,
		NumAmpm = null,
		NumSpace = null,
		NumDatesep = null,
		NumTimesep = null,
		MonthEnd = null,
		MonthSpace = null,
		MonthDatesep = null,
		NumDatesuff = null,
		NumTimesuff = null,
		DayOfWeek = null,
		YearSpace = null,
		YearDateSep = null,
		YearEnd = null,
		TimeZone = null,
		Era = null,
		NumUTCTimeMark = null,
		Unk = null,
		NumLocalTimeMark = null,
		Max = null,
	}

	internal delegate MatchNumberDelegate
	{

		public MatchNumberDelegate(object object, nint method) { }

		public virtual bool Invoke(ref __DTString str, int digitLen, out int result) { }

	}

	internal enum TM : int
	{
		NotSet = null,
		AM = null,
		PM = null,
	}

	internal static MatchNumberDelegate m_hebrewNumberParser; //Field offset: 0x0
	private static DS[][] dateParsingStates; //Field offset: 0x8

	private static DateTimeParse() { }

	private static bool AdjustHour(ref int hour, TM timeMark) { }

	private static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw) { }

	private static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly) { }

	private static bool AdjustTimeZoneToUniversal(ref DateTimeResult result) { }

	private static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles) { }

	private static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result) { }

	private static bool DateTimeOffsetTimeZonePostProcessing(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles) { }

	private static bool DetermineTimeZoneAdjustments(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly) { }

	private static bool DoStrictParse(ReadOnlySpan<char> s, ReadOnlySpan<char> formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	private static string ExpandPredefinedFormat(ReadOnlySpan<char> format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result) { }

	private static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles) { }

	private static Exception GetDateTimeParseException(ref DateTimeResult result) { }

	private static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles) { }

	private static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static Calendar GetJapaneseCalendarDefaultInstance() { }

	private static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	internal static Calendar GetTaiwanCalendarDefaultInstance() { }

	private static bool GetTimeOfN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetTimeOfNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetTimeOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	private static bool GetTimeZoneName(ref __DTString str) { }

	private static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order) { }

	private static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	private static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result) { }

	internal static bool IsDigit(char ch) { }

	private static bool Lex(DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	private static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	private static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	private static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref TM result) { }

	private static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	private static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	internal static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number) { }

	private static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	private static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref TM result) { }

	private static bool MatchWord(ref __DTString str, string target) { }

	internal static DateTime Parse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out TimeSpan offset) { }

	internal static DateTime Parse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	private static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	internal static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result) { }

	internal static bool ParseDigits(ref __DTString str, int digitLen, out int result) { }

	internal static DateTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	internal static DateTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out TimeSpan offset) { }

	internal static DateTime ParseExactMultiple(ReadOnlySpan<char> s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out TimeSpan offset) { }

	internal static DateTime ParseExactMultiple(ReadOnlySpan<char> s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	private static bool ParseFraction(ref __DTString str, out double result) { }

	private static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result) { }

	private static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result) { }

	private static bool ParseJapaneseEraStart(ref __DTString str, DateTimeFormatInfo dtfi) { }

	private static bool ParseSign(ref __DTString str, ref bool result) { }

	private static bool ParseTimeZone(ref __DTString str, ref TimeSpan result) { }

	private static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result) { }

	private static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok) { }

	internal static bool ProcessHebrewTerminalState(DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	internal static bool ProcessTerminalState(DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	private static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year) { }

	private static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year) { }

	private static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month) { }

	private static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day) { }

	private static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear) { }

	internal static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result) { }

	internal static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result, out TimeSpan offset) { }

	internal static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result) { }

	internal static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	internal static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset) { }

	internal static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result) { }

	internal static bool TryParseExactMultiple(ReadOnlySpan<char> s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result) { }

	internal static bool TryParseExactMultiple(ReadOnlySpan<char> s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset) { }

	internal static bool TryParseExactMultiple(ReadOnlySpan<char> s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	internal static bool TryParseQuoteString(ReadOnlySpan<char> format, int pos, StringBuilder result, out int returnValue) { }

	private static bool VerifyValidPunctuation(ref __DTString str) { }

}

