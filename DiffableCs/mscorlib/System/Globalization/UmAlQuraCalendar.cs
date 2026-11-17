namespace System.Globalization;

public class UmAlQuraCalendar : Calendar
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct StringParser
	{
		private ReadOnlySpan<char> _str; //Field offset: 0x0
		private char _ch; //Field offset: 0x10
		private int _pos; //Field offset: 0x14
		private int _len; //Field offset: 0x18

		internal void NextChar() { }

		internal char NextNonDigit() { }

		internal bool ParseInt(int max, out int i, ref TimeSpanResult result) { }

		internal bool ParseTime(out long time, ref TimeSpanResult result) { }

		internal void SkipBlanks() { }

		internal bool TryParse(ReadOnlySpan<char> input, ref TimeSpanResult result) { }

	}

	private static readonly DateMapping[] HijriYearInfo; //Field offset: 0x0
	internal static DateTime minDate; //Field offset: 0x8
	internal static DateTime maxDate; //Field offset: 0x10

	internal override int BaseCalendarID
	{
		 get { } //Length: 8
	}

	public override int[] Eras
	{
		 get { } //Length: 100
	}

	internal override int ID
	{
		 get { } //Length: 8
	}

	public override DateTime MaxSupportedDateTime
	{
		 get { } //Length: 88
	}

	public override DateTime MinSupportedDateTime
	{
		 get { } //Length: 88
	}

	public override int TwoDigitYearMax
	{
		 get { } //Length: 68
		 set { } //Length: 276
	}

	private static UmAlQuraCalendar() { }

	public UmAlQuraCalendar() { }

	internal static void CheckEraRange(int era) { }

	internal static void CheckTicksRange(long ticks) { }

	internal static void CheckYearMonthRange(int year, int month, int era) { }

	internal static void CheckYearRange(int year, int era) { }

	private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay) { }

	private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg) { }

	internal override int get_BaseCalendarID() { }

	public override int[] get_Eras() { }

	internal override int get_ID() { }

	public override DateTime get_MaxSupportedDateTime() { }

	public override DateTime get_MinSupportedDateTime() { }

	public override int get_TwoDigitYearMax() { }

	private static long GetAbsoluteDateUmAlQura(int year, int month, int day) { }

	internal virtual int GetDatePart(DateTime time, int part) { }

	public override int GetDayOfMonth(DateTime time) { }

	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	public override int GetDaysInMonth(int year, int month, int era) { }

	public override int GetDaysInYear(int year, int era) { }

	public override int GetEra(DateTime time) { }

	public override int GetMonth(DateTime time) { }

	public override int GetMonthsInYear(int year, int era) { }

	public override int GetYear(DateTime time) { }

	private static DateMapping[] InitDateMapping() { }

	public override bool IsLeapYear(int year, int era) { }

	internal static int RealGetDaysInYear(int year) { }

	public override void set_TwoDigitYearMax(int value) { }

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	public override int ToFourDigitYear(int year) { }

}

