namespace System.Globalization;

internal class CultureData
{
	internal struct DateMapping
	{
		internal int HijriMonthsLengthFlags; //Field offset: 0x0
		internal DateTime GregorianDate; //Field offset: 0x8

		internal DateMapping(int MonthsLengthFlags, int GYear, int GMonth, int GDay) { }

	}

	private static CultureData s_Invariant; //Field offset: 0x0
	private string sAM1159; //Field offset: 0x10
	private string sPM2359; //Field offset: 0x18
	private string sTimeSeparator; //Field offset: 0x20
	private string[] saLongTimes; //Field offset: 0x28
	private string[] saShortTimes; //Field offset: 0x30
	private int iFirstDayOfWeek; //Field offset: 0x38
	private int iFirstWeekOfYear; //Field offset: 0x3C
	private int[] waCalendars; //Field offset: 0x40
	private CalendarData[] calendars; //Field offset: 0x48
	private string sISO639Language; //Field offset: 0x50
	private readonly string sRealName; //Field offset: 0x58
	private bool bUseOverrides; //Field offset: 0x60
	private int calendarId; //Field offset: 0x64
	private int numberIndex; //Field offset: 0x68
	private int iDefaultAnsiCodePage; //Field offset: 0x6C
	private int iDefaultOemCodePage; //Field offset: 0x70
	private int iDefaultMacCodePage; //Field offset: 0x74
	private int iDefaultEbcdicCodePage; //Field offset: 0x78
	private bool isRightToLeft; //Field offset: 0x7C
	private string sListSeparator; //Field offset: 0x80

	internal int[] CalendarIds
	{
		 get { } //Length: 456
	}

	internal string CultureName
	{
		 get { } //Length: 8
	}

	internal int IFIRSTDAYOFWEEK
	{
		 get { } //Length: 8
	}

	internal int IFIRSTWEEKOFYEAR
	{
		 get { } //Length: 8
	}

	public static CultureData Invariant
	{
		 get { } //Length: 972
	}

	internal bool IsInvariantCulture
	{
		 get { } //Length: 12
	}

	internal string[] LongTimes
	{
		 get { } //Length: 24
	}

	internal string SAM1159
	{
		 get { } //Length: 8
	}

	internal string SCOMPAREINFO
	{
		 get { } //Length: 64
	}

	internal string[] ShortTimes
	{
		 get { } //Length: 24
	}

	internal string SISO639LANGNAME
	{
		 get { } //Length: 8
	}

	internal string SPM2359
	{
		 get { } //Length: 8
	}

	internal string STEXTINFO
	{
		 get { } //Length: 8
	}

	internal string TimeSeparator
	{
		 get { } //Length: 8
	}

	internal bool UseUserOverride
	{
		 get { } //Length: 8
	}

	private CultureData(string name) { }

	internal string[] AbbrevEraNames(int calendarId) { }

	internal string[] AbbreviatedDayNames(int calendarId) { }

	internal string[] AbbreviatedEnglishEraNames(int calendarId) { }

	internal string[] AbbreviatedGenitiveMonthNames(int calendarId) { }

	internal string[] AbbreviatedMonthNames(int calendarId) { }

	private int[] create_group_sizes_array(int gs0, int gs1) { }

	internal string DateSeparator(int calendarId) { }

	internal string[] DayNames(int calendarId) { }

	internal string[] EraNames(int calendarId) { }

	private void fill_culture_data(int datetimeIndex) { }

	private static byte* fill_number_data(int index, ref NumberFormatEntryManaged nfe) { }

	internal string[] GenitiveMonthNames(int calendarId) { }

	internal int[] get_CalendarIds() { }

	internal string get_CultureName() { }

	internal int get_IFIRSTDAYOFWEEK() { }

	internal int get_IFIRSTWEEKOFYEAR() { }

	public static CultureData get_Invariant() { }

	internal bool get_IsInvariantCulture() { }

	internal string[] get_LongTimes() { }

	internal string get_SAM1159() { }

	internal string get_SCOMPAREINFO() { }

	internal string[] get_ShortTimes() { }

	internal string get_SISO639LANGNAME() { }

	internal string get_SPM2359() { }

	internal string get_STEXTINFO() { }

	internal string get_TimeSeparator() { }

	internal bool get_UseUserOverride() { }

	public CalendarData GetCalendar(int calendarId) { }

	internal CalendarId[] GetCalendarIds() { }

	public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator) { }

	public static CultureData GetCultureData(string cultureName, bool useUserOverride) { }

	private static string GetDateSeparator(string format) { }

	internal void GetNFIValues(NumberFormatInfo nfi) { }

	private static string GetSeparator(string format, string timeParts) { }

	private static string idx2string(byte* data, int idx) { }

	private static int IndexOfTimePart(string format, int startIndex, string timeParts) { }

	internal string[] LeapYearMonthNames(int calendarId) { }

	internal string[] LongDates(int calendarId) { }

	internal string MonthDay(int calendarId) { }

	internal string[] MonthNames(int calendarId) { }

	internal static string ReescapeWin32String(string str) { }

	internal static string[] ReescapeWin32Strings(string[] array) { }

	internal string[] ShortDates(int calendarId) { }

	private static int strlen(byte* s) { }

	private static string UnescapeNlsString(string str, int start, int end) { }

	internal string[] YearMonths(int calendarId) { }

}

