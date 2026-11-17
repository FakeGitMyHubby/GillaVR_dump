namespace System.Globalization;

[ComVisible(True)]
public class HijriCalendar : Calendar
{
	public static readonly int HijriEra; //Field offset: 0x0
	internal static readonly int[] HijriMonthDays; //Field offset: 0x8
	internal static readonly DateTime calendarMinValue; //Field offset: 0x10
	internal static readonly DateTime calendarMaxValue; //Field offset: 0x18
	private int m_HijriAdvance; //Field offset: 0x1C

	public override int[] Eras
	{
		 get { } //Length: 156
	}

	public int HijriAdjustment
	{
		 get { } //Length: 104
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
		 set { } //Length: 268
	}

	private static HijriCalendar() { }

	public HijriCalendar() { }

	internal static void CheckEraRange(int era) { }

	internal static void CheckTicksRange(long ticks) { }

	internal static void CheckYearMonthRange(int year, int month, int era) { }

	internal static void CheckYearRange(int year, int era) { }

	private long DaysUpToHijriYear(int HijriYear) { }

	public override int[] get_Eras() { }

	public int get_HijriAdjustment() { }

	internal override int get_ID() { }

	public override DateTime get_MaxSupportedDateTime() { }

	public override DateTime get_MinSupportedDateTime() { }

	public override int get_TwoDigitYearMax() { }

	private long GetAbsoluteDateHijri(int y, int m, int d) { }

	private static int GetAdvanceHijriDate() { }

	internal virtual int GetDatePart(long ticks, int part) { }

	public override int GetDayOfMonth(DateTime time) { }

	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	public override int GetDaysInMonth(int year, int month, int era) { }

	public override int GetDaysInYear(int year, int era) { }

	public override int GetEra(DateTime time) { }

	public override int GetMonth(DateTime time) { }

	public override int GetMonthsInYear(int year, int era) { }

	public override int GetYear(DateTime time) { }

	public override bool IsLeapYear(int year, int era) { }

	public override void set_TwoDigitYearMax(int value) { }

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	public override int ToFourDigitYear(int year) { }

}

