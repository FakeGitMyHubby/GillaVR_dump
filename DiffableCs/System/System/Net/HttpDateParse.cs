namespace System.Net;

internal static class HttpDateParse
{
	private const int BASE_DEC = null; //Field offset: 0x0
	private const int DATE_TOKEN_JUNE = null; //Field offset: 0x0
	private const int DATE_TOKEN_JULY = null; //Field offset: 0x0
	private const int DATE_TOKEN_AUGUST = null; //Field offset: 0x0
	private const int DATE_TOKEN_SEPTEMBER = null; //Field offset: 0x0
	private const int DATE_TOKEN_OCTOBER = null; //Field offset: 0x0
	private const int DATE_TOKEN_NOVEMBER = null; //Field offset: 0x0
	private const int DATE_TOKEN_DECEMBER = null; //Field offset: 0x0
	private const int DATE_TOKEN_LAST_MONTH = null; //Field offset: 0x0
	private const int DATE_TOKEN_SUNDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_MONDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_TUESDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_WEDNESDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_THURSDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_FRIDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_SATURDAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_LAST_DAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_GMT = null; //Field offset: 0x0
	private const int DATE_TOKEN_MAY = null; //Field offset: 0x0
	private const int DATE_TOKEN_LAST = null; //Field offset: 0x0
	private const int DATE_TOKEN_APRIL = null; //Field offset: 0x0
	private const int DATE_TOKEN_FEBRUARY = null; //Field offset: 0x0
	private const int DATE_INDEX_DAY_OF_WEEK = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_DAY = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_MONTH = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_YEAR = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_HRS = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_MINS = null; //Field offset: 0x0
	private const int DATE_1123_INDEX_SECS = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_MONTH = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_DAY = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_HRS = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_MINS = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_SECS = null; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_YEAR = null; //Field offset: 0x0
	private const int DATE_INDEX_TZ = null; //Field offset: 0x0
	private const int DATE_INDEX_LAST = null; //Field offset: 0x0
	private const int MAX_FIELD_DATE_ENTRIES = null; //Field offset: 0x0
	private const int DATE_TOKEN_JANUARY = null; //Field offset: 0x0
	private const int DATE_TOKEN_Microsoft = null; //Field offset: 0x0
	private const int DATE_TOKEN_ERROR = null; //Field offset: 0x0

	private static char MAKE_UPPER(char c) { }

	private static int MapDayMonthToDword(char[] lpszDay, int index) { }

	public static bool ParseHttpDate(string DateString, out DateTime dtOut) { }

}

