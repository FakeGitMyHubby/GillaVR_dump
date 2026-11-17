namespace System.Globalization;

[ComVisible(True)]
public class JapaneseCalendar : Calendar
{
	internal static readonly DateTime calendarMinValue; //Field offset: 0x0
	internal static EraInfo[] japaneseEraInfo; //Field offset: 0x8
	internal static Calendar s_defaultInstance; //Field offset: 0x10
	internal GregorianCalendarHelper helper; //Field offset: 0x20

	public override int[] Eras
	{
		 get { } //Length: 20
	}

	internal override int ID
	{
		 get { } //Length: 8
	}

	[ComVisible(False)]
	public override DateTime MaxSupportedDateTime
	{
		 get { } //Length: 88
	}

	[ComVisible(False)]
	public override DateTime MinSupportedDateTime
	{
		 get { } //Length: 88
	}

	public override int TwoDigitYearMax
	{
		 get { } //Length: 68
		 set { } //Length: 304
	}

	private static JapaneseCalendar() { }

	public JapaneseCalendar() { }

	internal static string[] EnglishEraNames() { }

	internal static string[] EraNames() { }

	public override int[] get_Eras() { }

	internal override int get_ID() { }

	public override DateTime get_MaxSupportedDateTime() { }

	public override DateTime get_MinSupportedDateTime() { }

	public override int get_TwoDigitYearMax() { }

	public override int GetDayOfMonth(DateTime time) { }

	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	public override int GetDaysInMonth(int year, int month, int era) { }

	public override int GetDaysInYear(int year, int era) { }

	internal static Calendar GetDefaultInstance() { }

	public override int GetEra(DateTime time) { }

	internal static EraInfo[] GetEraInfo() { }

	private static EraInfo[] GetErasFromRegistry() { }

	public override int GetMonth(DateTime time) { }

	public override int GetMonthsInYear(int year, int era) { }

	public override int GetYear(DateTime time) { }

	public override bool IsLeapYear(int year, int era) { }

	internal override bool IsValidYear(int year, int era) { }

	public override void set_TwoDigitYearMax(int value) { }

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	public override int ToFourDigitYear(int year) { }

}

