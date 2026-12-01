namespace System.Globalization;

public sealed class DateTimeFormatInfo : IEncoderDirect<ImageBufferNative>, T
{
	private struct VectorSizeHelper
	{
		internal Vector<R> _placeholder; //Field offset: 0x0
		internal byte _byte; //Field offset: 0x0

	}

	private static DateTimeFormatInfo s_invariantInfo; //Field offset: 0x0
	internal const string KoreanYearSuff = null; //Field offset: 0x0
	internal const string CJKDaySuff = null; //Field offset: 0x0
	internal const string CJKMonthSuff = null; //Field offset: 0x0
	internal const string CJKYearSuff = null; //Field offset: 0x0
	internal const string IgnorableComma = null; //Field offset: 0x0
	internal const string IgnorablePeriod = null; //Field offset: 0x0
	internal const string KoreanMonthSuff = null; //Field offset: 0x0
	private const string invariantTimeSeparator = null; //Field offset: 0x0
	private const string dateSeparatorOrTimeZoneOffset = null; //Field offset: 0x0
	private const int SECOND_PRIME = null; //Field offset: 0x0
	private const int TOKEN_HASH_SIZE = null; //Field offset: 0x0
	internal const DateTimeStyles InvalidDateTimeStyles = null; //Field offset: 0x0
	internal const string RoundtripDateTimeUnfixed = null; //Field offset: 0x0
	internal const string RoundtripFormat = null; //Field offset: 0x0
	private const string invariantDateSeparator = null; //Field offset: 0x0
	private const int DEFAULT_ALL_DATETIMES_SIZE = null; //Field offset: 0x0
	internal const string KoreanDaySuff = null; //Field offset: 0x0
	private const string universalSortableDateTimePattern = null; //Field offset: 0x0
	internal const string EnglishLangName = null; //Field offset: 0x0
	internal const string JapaneseLangName = null; //Field offset: 0x0
	internal const string KoreanLangName = null; //Field offset: 0x0
	internal const string ZuluName = null; //Field offset: 0x0
	internal const string GMTName = null; //Field offset: 0x0
	internal const string LocalTimeMark = null; //Field offset: 0x0
	internal const string KoreanHourSuff = null; //Field offset: 0x0
	internal const string JapaneseEraStart = null; //Field offset: 0x0
	internal const string CJKMinuteSuff = null; //Field offset: 0x0
	internal const string ChineseHourSuff = null; //Field offset: 0x0
	internal const string CJKHourSuff = null; //Field offset: 0x0
	internal const string KoreanSecondSuff = null; //Field offset: 0x0
	internal const string KoreanMinuteSuff = null; //Field offset: 0x0
	private const string rfc1123Pattern = null; //Field offset: 0x0
	private const string sortableDateTimePattern = null; //Field offset: 0x0
	internal const string CJKSecondSuff = null; //Field offset: 0x0
	private static readonly char[] s_monthSpaces; //Field offset: 0x8
	private static DateTimeFormatInfo s_jajpDTFI; //Field offset: 0x10
	private static DateTimeFormatInfo s_zhtwDTFI; //Field offset: 0x18
	private CultureData _cultureData; //Field offset: 0x10
	private string _name; //Field offset: 0x18
	private string _langName; //Field offset: 0x20
	private CompareInfo _compareInfo; //Field offset: 0x28
	private CultureInfo _cultureInfo; //Field offset: 0x30
	private string amDesignator; //Field offset: 0x38
	private string pmDesignator; //Field offset: 0x40
	private string dateSeparator; //Field offset: 0x48
	private string generalShortTimePattern; //Field offset: 0x50
	private string generalLongTimePattern; //Field offset: 0x58
	private string timeSeparator; //Field offset: 0x60
	private string monthDayPattern; //Field offset: 0x68
	private string dateTimeOffsetPattern; //Field offset: 0x70
	private Calendar calendar; //Field offset: 0x78
	private int firstDayOfWeek; //Field offset: 0x80
	private int calendarWeekRule; //Field offset: 0x84
	private string fullDateTimePattern; //Field offset: 0x88
	private string[] abbreviatedDayNames; //Field offset: 0x90
	private string[] m_superShortDayNames; //Field offset: 0x98
	private string[] dayNames; //Field offset: 0xA0
	private string[] abbreviatedMonthNames; //Field offset: 0xA8
	private string[] monthNames; //Field offset: 0xB0
	private string[] genitiveMonthNames; //Field offset: 0xB8
	private string[] m_genitiveAbbreviatedMonthNames; //Field offset: 0xC0
	private string[] leapYearMonthNames; //Field offset: 0xC8
	private string longDatePattern; //Field offset: 0xD0
	private string shortDatePattern; //Field offset: 0xD8
	private string yearMonthPattern; //Field offset: 0xE0
	private string longTimePattern; //Field offset: 0xE8
	private string shortTimePattern; //Field offset: 0xF0
	private string[] allYearMonthPatterns; //Field offset: 0xF8
	private string[] allShortDatePatterns; //Field offset: 0x100
	private string[] allLongDatePatterns; //Field offset: 0x108
	private string[] allShortTimePatterns; //Field offset: 0x110
	private string[] allLongTimePatterns; //Field offset: 0x118
	private string[] m_eraNames; //Field offset: 0x120
	private string[] m_abbrevEraNames; //Field offset: 0x128
	private string[] m_abbrevEnglishEraNames; //Field offset: 0x130
	private CalendarId[] optionalCalendars; //Field offset: 0x138
	internal bool _isReadOnly; //Field offset: 0x140
	private DateTimeFormatFlags formatFlags; //Field offset: 0x144
	private string _fullTimeSpanPositivePattern; //Field offset: 0x148
	private string _fullTimeSpanNegativePattern; //Field offset: 0x150
	private TokenHashValue[] _dtfiTokenHash; //Field offset: 0x158

	public string[] AbbreviatedDayNames
	{
		 get { } //Length: 132
	}

	internal string[] AbbreviatedEnglishEraNames
	{
		 get { } //Length: 100
	}

	internal string[] AbbreviatedEraNames
	{
		 get { } //Length: 100
	}

	public string[] AbbreviatedMonthNames
	{
		 get { } //Length: 132
	}

	private string[] AllLongDatePatterns
	{
		 get { } //Length: 116
	}

	private string[] AllLongTimePatterns
	{
		 get { } //Length: 116
	}

	private string[] AllShortDatePatterns
	{
		 get { } //Length: 116
	}

	private string[] AllShortTimePatterns
	{
		 get { } //Length: 116
	}

	private string[] AllYearMonthPatterns
	{
		 get { } //Length: 116
	}

	public string AMDesignator
	{
		 get { } //Length: 60
	}

	public Calendar Calendar
	{
		 get { } //Length: 8
		 set { } //Length: 1020
	}

	internal CompareInfo CompareInfo
	{
		 get { } //Length: 148
	}

	private CultureInfo Culture
	{
		 get { } //Length: 140
	}

	private string CultureName
	{
		 get { } //Length: 60
	}

	public static DateTimeFormatInfo CurrentInfo
	{
		 get { } //Length: 256
	}

	public string DateSeparator
	{
		 get { } //Length: 108
	}

	internal string DateTimeOffsetPattern
	{
		 get { } //Length: 428
	}

	public string[] DayNames
	{
		 get { } //Length: 132
	}

	internal string[] EraNames
	{
		 get { } //Length: 100
	}

	internal DateTimeFormatFlags FormatFlags
	{
		 get { } //Length: 24
	}

	public string FullDateTimePattern
	{
		 get { } //Length: 136
	}

	internal string FullTimeSpanNegativePattern
	{
		 get { } //Length: 120
	}

	internal string FullTimeSpanPositivePattern
	{
		 get { } //Length: 220
	}

	internal string GeneralLongTimePattern
	{
		 get { } //Length: 136
	}

	internal string GeneralShortTimePattern
	{
		 get { } //Length: 136
	}

	internal bool HasForceTwoDigitYears
	{
		 get { } //Length: 52
	}

	internal bool HasSpacesInDayNames
	{
		 get { } //Length: 40
	}

	internal bool HasSpacesInMonthNames
	{
		 get { } //Length: 40
	}

	internal bool HasYearMonthAdjustment
	{
		 get { } //Length: 40
	}

	public static DateTimeFormatInfo InvariantInfo
	{
		 get { } //Length: 224
	}

	public bool IsReadOnly
	{
		 get { } //Length: 164
	}

	private string LanguageName
	{
		 get { } //Length: 60
	}

	public string LongDatePattern
	{
		 get { } //Length: 76
	}

	public string LongTimePattern
	{
		 get { } //Length: 76
	}

	public string MonthDayPattern
	{
		 get { } //Length: 108
	}

	public string[] MonthGenitiveNames
	{
		 get { } //Length: 128
	}

	public string[] MonthNames
	{
		 get { } //Length: 132
	}

	private CalendarId[] OptionalCalendars
	{
		 get { } //Length: 64
	}

	public string PMDesignator
	{
		 get { } //Length: 60
	}

	public string RFC1123Pattern
	{
		 get { } //Length: 64
	}

	public string ShortDatePattern
	{
		 get { } //Length: 76
	}

	public string ShortTimePattern
	{
		 get { } //Length: 76
	}

	public string SortableDateTimePattern
	{
		 get { } //Length: 64
	}

	public string TimeSeparator
	{
		 get { } //Length: 60
	}

	private string[] UnclonedLongDatePatterns
	{
		 get { } //Length: 100
	}

	private string[] UnclonedLongTimePatterns
	{
		 get { } //Length: 64
	}

	private string[] UnclonedShortDatePatterns
	{
		 get { } //Length: 100
	}

	private string[] UnclonedShortTimePatterns
	{
		 get { } //Length: 64
	}

	private string[] UnclonedYearMonthPatterns
	{
		 get { } //Length: 108
	}

	public string UniversalSortableDateTimePattern
	{
		 get { } //Length: 64
	}

	public string YearMonthPattern
	{
		 get { } //Length: 76
	}

	private static DateTimeFormatInfo() { }

	public DateTimeFormatInfo() { }

	internal DateTimeFormatInfo(CultureData cultureData, Calendar cal) { }

	private void AddMonthNames(TokenHashValue[] temp, string monthPostfix) { }

	private void ClearTokenHashTable() { }

	public object Clone() { }

	private bool CompareStringIgnoreCaseOptimized(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	internal TokenHashValue[] CreateTokenHashTable() { }

	public string[] get_AbbreviatedDayNames() { }

	internal string[] get_AbbreviatedEnglishEraNames() { }

	internal string[] get_AbbreviatedEraNames() { }

	public string[] get_AbbreviatedMonthNames() { }

	private string[] get_AllLongDatePatterns() { }

	private string[] get_AllLongTimePatterns() { }

	private string[] get_AllShortDatePatterns() { }

	private string[] get_AllShortTimePatterns() { }

	private string[] get_AllYearMonthPatterns() { }

	public string get_AMDesignator() { }

	public Calendar get_Calendar() { }

	internal CompareInfo get_CompareInfo() { }

	private CultureInfo get_Culture() { }

	private string get_CultureName() { }

	public static DateTimeFormatInfo get_CurrentInfo() { }

	public string get_DateSeparator() { }

	internal string get_DateTimeOffsetPattern() { }

	public string[] get_DayNames() { }

	internal string[] get_EraNames() { }

	internal DateTimeFormatFlags get_FormatFlags() { }

	public string get_FullDateTimePattern() { }

	internal string get_FullTimeSpanNegativePattern() { }

	internal string get_FullTimeSpanPositivePattern() { }

	internal string get_GeneralLongTimePattern() { }

	internal string get_GeneralShortTimePattern() { }

	internal bool get_HasForceTwoDigitYears() { }

	internal bool get_HasSpacesInDayNames() { }

	internal bool get_HasSpacesInMonthNames() { }

	internal bool get_HasYearMonthAdjustment() { }

	public static DateTimeFormatInfo get_InvariantInfo() { }

	public bool get_IsReadOnly() { }

	private string get_LanguageName() { }

	public string get_LongDatePattern() { }

	public string get_LongTimePattern() { }

	public string get_MonthDayPattern() { }

	public string[] get_MonthGenitiveNames() { }

	public string[] get_MonthNames() { }

	private CalendarId[] get_OptionalCalendars() { }

	public string get_PMDesignator() { }

	public string get_RFC1123Pattern() { }

	public string get_ShortDatePattern() { }

	public string get_ShortTimePattern() { }

	public string get_SortableDateTimePattern() { }

	public string get_TimeSeparator() { }

	private string[] get_UnclonedLongDatePatterns() { }

	private string[] get_UnclonedLongTimePatterns() { }

	private string[] get_UnclonedShortDatePatterns() { }

	private string[] get_UnclonedShortTimePatterns() { }

	private string[] get_UnclonedYearMonthPatterns() { }

	public string get_UniversalSortableDateTimePattern() { }

	public string get_YearMonthPattern() { }

	public string GetAbbreviatedDayName(DayOfWeek dayofweek) { }

	public string GetAbbreviatedEraName(int era) { }

	public string GetAbbreviatedMonthName(int month) { }

	public string[] GetAllDateTimePatterns(char format) { }

	private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString) { }

	public string GetDayName(DayOfWeek dayofweek) { }

	public string GetEraName(int era) { }

	public object GetFormat(Type formatType) { }

	public static DateTimeFormatInfo GetInstance(IFormatProvider provider) { }

	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI() { }

	private static string[] GetMergedPatterns(string[] patterns, string defaultPattern) { }

	public string GetMonthName(int month) { }

	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI() { }

	private DateTimeFormatFlags InitializeFormatFlags() { }

	private void InitializeOverridableProperties(CultureData cultureData, int calendarId) { }

	private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe) { }

	private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue) { }

	private string[] internalGetAbbreviatedDayOfWeekNames() { }

	private string[] internalGetAbbreviatedDayOfWeekNamesCore() { }

	private string[] internalGetAbbreviatedMonthNames() { }

	private string[] internalGetAbbreviatedMonthNamesCore() { }

	private string[] internalGetDayOfWeekNames() { }

	private string[] internalGetDayOfWeekNamesCore() { }

	private string[] internalGetGenitiveMonthNames(bool abbreviated) { }

	internal string[] internalGetLeapYearMonthNames() { }

	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated) { }

	private string[] internalGetMonthNames() { }

	private string[] internalGetMonthNamesCore() { }

	private bool IsAllowedJapaneseTokenFollowedByNonSpaceLetter(string tokenString, char nextCh) { }

	private static bool IsHebrewChar(char ch) { }

	private static bool IsJapaneseCalendar(Calendar calendar) { }

	private void PopulateSpecialTokenHashTable(TokenHashValue[] temp, ref bool useDateSepAsIgnorableSymbol) { }

	public static DateTimeFormatInfo ReadOnly(DateTimeFormatInfo dtfi) { }

	public void set_Calendar(Calendar value) { }

	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str) { }

	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number) { }

	internal static void ValidateStyles(DateTimeStyles style, string parameterName) { }

	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName) { }

}

