namespace System.Globalization;

internal static class TimeSpanParse
{
	internal struct FormatLiterals
	{
		internal string AppCompatLiteral; //Field offset: 0x0
		internal int dd; //Field offset: 0x8
		internal int hh; //Field offset: 0xC
		internal int mm; //Field offset: 0x10
		internal int ss; //Field offset: 0x14
		internal int ff; //Field offset: 0x18
		private string[] _literals; //Field offset: 0x20

		internal string DayHourSep
		{
			 get { } //Length: 44
		}

		internal string End
		{
			 get { } //Length: 44
		}

		internal string HourMinuteSep
		{
			 get { } //Length: 44
		}

		internal string MinuteSecondSep
		{
			 get { } //Length: 44
		}

		internal string SecondFractionSep
		{
			 get { } //Length: 44
		}

		internal string Start
		{
			 get { } //Length: 40
		}

		internal string get_DayHourSep() { }

		internal string get_End() { }

		internal string get_HourMinuteSep() { }

		internal string get_MinuteSecondSep() { }

		internal string get_SecondFractionSep() { }

		internal string get_Start() { }

		internal void Init(ReadOnlySpan<char> format, bool useInvariantFieldLengths) { }

		internal static FormatLiterals InitInvariant(bool isNegative) { }

	}

	private enum ParseFailureKind : byte
	{
		None = null,
		ArgumentNull = null,
		Format = null,
		FormatWithParameter = null,
		Overflow = null,
	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct TimeSpanRawInfo
	{
		internal TTT _lastSeenTTT; //Field offset: 0x0
		internal int _tokenCount; //Field offset: 0x4
		internal int _sepCount; //Field offset: 0x8
		internal int _numCount; //Field offset: 0xC
		private FormatLiterals _posLoc; //Field offset: 0x10
		private FormatLiterals _negLoc; //Field offset: 0x38
		private bool _posLocInit; //Field offset: 0x60
		private bool _negLocInit; //Field offset: 0x61
		private string _fullPosPattern; //Field offset: 0x68
		private string _fullNegPattern; //Field offset: 0x70
		internal TimeSpanToken _numbers0; //Field offset: 0x78
		internal TimeSpanToken _numbers1; //Field offset: 0x98
		internal TimeSpanToken _numbers2; //Field offset: 0xB8
		internal TimeSpanToken _numbers3; //Field offset: 0xD8
		internal TimeSpanToken _numbers4; //Field offset: 0xF8
		internal ReadOnlySpan<char> _literals0; //Field offset: 0x118
		internal ReadOnlySpan<char> _literals1; //Field offset: 0x128
		internal ReadOnlySpan<char> _literals2; //Field offset: 0x138
		internal ReadOnlySpan<char> _literals3; //Field offset: 0x148
		internal ReadOnlySpan<char> _literals4; //Field offset: 0x158
		internal ReadOnlySpan<char> _literals5; //Field offset: 0x168

		internal FormatLiterals NegativeInvariant
		{
			 get { } //Length: 108
		}

		internal FormatLiterals NegativeLocalized
		{
			 get { } //Length: 180
		}

		internal FormatLiterals PositiveInvariant
		{
			 get { } //Length: 104
		}

		internal FormatLiterals PositiveLocalized
		{
			 get { } //Length: 176
		}

		private bool AddNum(TimeSpanToken num, ref TimeSpanResult result) { }

		private bool AddSep(ReadOnlySpan<char> sep, ref TimeSpanResult result) { }

		internal bool FullAppCompatMatch(FormatLiterals pattern) { }

		internal bool FullDHMMatch(FormatLiterals pattern) { }

		internal bool FullDHMSMatch(FormatLiterals pattern) { }

		internal bool FullDMatch(FormatLiterals pattern) { }

		internal bool FullHMMatch(FormatLiterals pattern) { }

		internal bool FullHMSFMatch(FormatLiterals pattern) { }

		internal bool FullHMSMatch(FormatLiterals pattern) { }

		internal bool FullMatch(FormatLiterals pattern) { }

		internal FormatLiterals get_NegativeInvariant() { }

		internal FormatLiterals get_NegativeLocalized() { }

		internal FormatLiterals get_PositiveInvariant() { }

		internal FormatLiterals get_PositiveLocalized() { }

		internal void Init(DateTimeFormatInfo dtfi) { }

		internal bool PartialAppCompatMatch(FormatLiterals pattern) { }

		internal bool ProcessToken(ref TimeSpanToken tok, ref TimeSpanResult result) { }

	}

	private struct TimeSpanResult
	{
		internal TimeSpan parsedTimeSpan; //Field offset: 0x0
		private readonly bool _throwOnFailure; //Field offset: 0x8

		internal TimeSpanResult(bool throwOnFailure) { }

		internal bool SetFailure(ParseFailureKind kind, string resourceKey, object messageArgument = null, string argumentName = null) { }

	}

	[Flags]
	private enum TimeSpanStandardStyles : byte
	{
		None = null,
		Invariant = null,
		Localized = null,
		RequireFull = null,
		Any = null,
	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct TimeSpanToken
	{
		internal TTT _ttt; //Field offset: 0x0
		internal int _num; //Field offset: 0x4
		internal int _zeroes; //Field offset: 0x8
		internal ReadOnlySpan<char> _sep; //Field offset: 0x10

		public TimeSpanToken(TTT type) { }

		public TimeSpanToken(int number) { }

		public TimeSpanToken(int number, int leadingZeroes) { }

		public TimeSpanToken(TTT type, int number, int leadingZeroes, ReadOnlySpan<char> separator) { }

		public bool IsInvalidFraction() { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct TimeSpanTokenizer
	{
		private ReadOnlySpan<char> _value; //Field offset: 0x0
		private int _pos; //Field offset: 0x10

		internal bool EOL
		{
			 get { } //Length: 76
		}

		internal char NextChar
		{
			 get { } //Length: 96
		}

		internal TimeSpanTokenizer(ReadOnlySpan<char> input) { }

		internal TimeSpanTokenizer(ReadOnlySpan<char> input, int startPosition) { }

		internal void BackOne() { }

		internal bool get_EOL() { }

		internal char get_NextChar() { }

		internal TimeSpanToken GetNextToken() { }

	}

	private enum TTT : byte
	{
		None = null,
		End = null,
		Num = null,
		Sep = null,
		NumOverflow = null,
	}


	internal static TimeSpan Parse(ReadOnlySpan<char> input, IFormatProvider formatProvider) { }

	private static bool ParseExactDigits(ref TimeSpanTokenizer tokenizer, int minDigitLength, int maxDigitLength, out int zeroes, out int result) { }

	private static bool ParseExactDigits(ref TimeSpanTokenizer tokenizer, int minDigitLength, out int result) { }

	private static bool ParseExactLiteral(ref TimeSpanTokenizer tokenizer, StringBuilder enquotedString) { }

	internal static long Pow10(int pow) { }

	private static bool ProcessTerminal_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool ProcessTerminal_DHMSF(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool ProcessTerminal_HM(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool ProcessTerminal_HM_S_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool ProcessTerminal_HMS_F_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool ProcessTerminalState(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	private static bool TryParseByFormat(ReadOnlySpan<char> input, ReadOnlySpan<char> format, TimeSpanStyles styles, ref TimeSpanResult result) { }

	internal static bool TryParseExact(ReadOnlySpan<char> input, ReadOnlySpan<char> format, IFormatProvider formatProvider, TimeSpanStyles styles, out TimeSpan result) { }

	private static bool TryParseExactTimeSpan(ReadOnlySpan<char> input, ReadOnlySpan<char> format, IFormatProvider formatProvider, TimeSpanStyles styles, ref TimeSpanResult result) { }

	private static bool TryParseTimeSpan(ReadOnlySpan<char> input, TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanResult result) { }

	private static bool TryParseTimeSpanConstant(ReadOnlySpan<char> input, ref TimeSpanResult result) { }

	private static bool TryTimeToTicks(bool positive, TimeSpanToken days, TimeSpanToken hours, TimeSpanToken minutes, TimeSpanToken seconds, TimeSpanToken fraction, out long result) { }

}

