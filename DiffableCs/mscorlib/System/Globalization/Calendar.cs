namespace System.Globalization;

[ComVisible(True)]
public abstract class Calendar : T
{
	internal int m_currentEraValue; //Field offset: 0x10
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; //Field offset: 0x14
	internal int twoDigitYearMax; //Field offset: 0x18

	internal virtual int BaseCalendarID
	{
		 get { } //Length: 12
	}

	internal virtual int CurrentEraValue
	{
		 get { } //Length: 140
	}

	public abstract int[] Eras
	{
		 get { } //Length: 0
	}

	internal virtual int ID
	{
		 get { } //Length: 8
	}

	[ComVisible(False)]
	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	[ComVisible(False)]
	public virtual DateTime MaxSupportedDateTime
	{
		 get { } //Length: 88
	}

	[ComVisible(False)]
	public virtual DateTime MinSupportedDateTime
	{
		 get { } //Length: 88
	}

	public virtual int TwoDigitYearMax
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	protected Calendar() { }

	[ComVisible(False)]
	public virtual object Clone() { }

	internal virtual int get_BaseCalendarID() { }

	internal virtual int get_CurrentEraValue() { }

	public abstract int[] get_Eras() { }

	internal virtual int get_ID() { }

	public bool get_IsReadOnly() { }

	public virtual DateTime get_MaxSupportedDateTime() { }

	public virtual DateTime get_MinSupportedDateTime() { }

	public virtual int get_TwoDigitYearMax() { }

	public abstract int GetDayOfMonth(DateTime time) { }

	public abstract DayOfWeek GetDayOfWeek(DateTime time) { }

	public abstract int GetDaysInMonth(int year, int month, int era) { }

	public abstract int GetDaysInYear(int year, int era) { }

	public abstract int GetEra(DateTime time) { }

	public abstract int GetMonth(DateTime time) { }

	public abstract int GetMonthsInYear(int year, int era) { }

	internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue) { }

	public abstract int GetYear(DateTime time) { }

	public abstract bool IsLeapYear(int year, int era) { }

	public virtual bool IsLeapYear(int year) { }

	internal virtual bool IsValidDay(int year, int month, int day, int era) { }

	internal virtual bool IsValidMonth(int year, int month, int era) { }

	internal virtual bool IsValidYear(int year, int era) { }

	[ComVisible(False)]
	public static Calendar ReadOnly(Calendar calendar) { }

	public virtual void set_TwoDigitYearMax(int value) { }

	internal void SetReadOnlyState(bool readOnly) { }

	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	public virtual int ToFourDigitYear(int year) { }

	internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	internal void VerifyWritable() { }

}

