namespace System;

public struct DateTime : T, Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>, T, Func<string, string, Action<bool, string>, Task>, T, Func<Vector3, Vector3, T, EventBase>, T
{
	private const long TicksPerMillisecond = null; //Field offset: 0x0
	private const string DateDataField = null; //Field offset: 0x0
	private const double OADateMinAsDouble = null; //Field offset: 0x0
	private const double OADateMaxAsDouble = null; //Field offset: 0x0
	private const int DatePartYear = null; //Field offset: 0x0
	private const int DatePartDayOfYear = null; //Field offset: 0x0
	private const int DatePartMonth = null; //Field offset: 0x0
	private const int DatePartDay = null; //Field offset: 0x0
	private static readonly int[] s_daysToMonth365; //Field offset: 0x0
	private const long DoubleDateOffset = null; //Field offset: 0x0
	private const ulong TicksMask = null; //Field offset: 0x0
	private const ulong LocalMask = null; //Field offset: 0x0
	private const long TicksCeiling = null; //Field offset: 0x0
	private const ulong KindUnspecified = null; //Field offset: 0x0
	private const ulong KindUtc = null; //Field offset: 0x0
	private const ulong KindLocal = null; //Field offset: 0x0
	private const ulong KindLocalAmbiguousDst = null; //Field offset: 0x0
	private const int KindShift = null; //Field offset: 0x0
	private const string TicksField = null; //Field offset: 0x0
	private const ulong FlagsMask = null; //Field offset: 0x0
	private const long FileTimeOffset = null; //Field offset: 0x0
	private const long OADateMinAsTicks = null; //Field offset: 0x0
	private const long MaxMillis = null; //Field offset: 0x0
	private const long TicksPerHour = null; //Field offset: 0x0
	private const long TicksPerDay = null; //Field offset: 0x0
	private const int MillisPerSecond = null; //Field offset: 0x0
	private const int MillisPerMinute = null; //Field offset: 0x0
	private const int MillisPerHour = null; //Field offset: 0x0
	private const int MillisPerDay = null; //Field offset: 0x0
	private const int DaysPerYear = null; //Field offset: 0x0
	private const int DaysPer4Years = null; //Field offset: 0x0
	internal const long UnixEpochTicks = null; //Field offset: 0x0
	private const long TicksPerMinute = null; //Field offset: 0x0
	private const long TicksPerSecond = null; //Field offset: 0x0
	private const int DaysPer100Years = null; //Field offset: 0x0
	private const int DaysPer400Years = null; //Field offset: 0x0
	private const int DaysTo1601 = null; //Field offset: 0x0
	private const int DaysTo1899 = null; //Field offset: 0x0
	internal const int DaysTo1970 = null; //Field offset: 0x0
	private const int DaysTo10000 = null; //Field offset: 0x0
	internal const long MinTicks = null; //Field offset: 0x0
	internal const long MaxTicks = null; //Field offset: 0x0
	private static readonly int[] s_daysToMonth366; //Field offset: 0x8
	public static readonly DateTime MinValue; //Field offset: 0x10
	public static readonly DateTime MaxValue; //Field offset: 0x18
	public static readonly DateTime UnixEpoch; //Field offset: 0x20
	private readonly ulong _dateData; //Field offset: 0x0

	public DateTime Date
	{
		 get { } //Length: 136
	}

	public int Day
	{
		 get { } //Length: 88
	}

	public DayOfWeek DayOfWeek
	{
		 get { } //Length: 140
	}

	public int Hour
	{
		 get { } //Length: 136
	}

	private ulong InternalKind
	{
		 get { } //Length: 12
	}

	internal long InternalTicks
	{
		 get { } //Length: 12
	}

	public DateTimeKind Kind
	{
		 get { } //Length: 112
	}

	public int Millisecond
	{
		 get { } //Length: 140
	}

	public int Minute
	{
		 get { } //Length: 136
	}

	public int Month
	{
		 get { } //Length: 88
	}

	public static DateTime Now
	{
		 get { } //Length: 296
	}

	public int Second
	{
		 get { } //Length: 136
	}

	public long Ticks
	{
		 get { } //Length: 88
	}

	public TimeSpan TimeOfDay
	{
		 get { } //Length: 128
	}

	public static DateTime UtcNow
	{
		 get { } //Length: 100
	}

	public int Year
	{
		 get { } //Length: 88
	}

	private static DateTime() { }

	private DateTime(SerializationInfo info, StreamingContext context) { }

	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar) { }

	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind) { }

	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	public DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind) { }

	public DateTime(long ticks) { }

	public DateTime(int year, int month, int day) { }

	internal DateTime(long ticks, DateTimeKind kind, bool isAmbiguousDst) { }

	public DateTime(long ticks, DateTimeKind kind) { }

	private DateTime(ulong dateData) { }

	public DateTime(int year, int month, int day, int hour, int minute, int second) { }

	private DateTime Add(double value, int scale) { }

	public DateTime Add(TimeSpan value) { }

	public DateTime AddDays(double value) { }

	public DateTime AddHours(double value) { }

	public DateTime AddMilliseconds(double value) { }

	public DateTime AddMinutes(double value) { }

	public DateTime AddMonths(int months) { }

	public DateTime AddSeconds(double value) { }

	public DateTime AddTicks(long value) { }

	public DateTime AddYears(int value) { }

	public static int Compare(DateTime t1, DateTime t2) { }

	public int CompareTo(object value) { }

	public int CompareTo(DateTime value) { }

	private static long DateToTicks(int year, int month, int day) { }

	public static int DaysInMonth(int year, int month) { }

	public override bool Equals(object value) { }

	public bool Equals(DateTime value) { }

	public static DateTime FromBinary(long dateData) { }

	internal static DateTime FromBinaryRaw(long dateData) { }

	public DateTime get_Date() { }

	public int get_Day() { }

	public DayOfWeek get_DayOfWeek() { }

	public int get_Hour() { }

	private ulong get_InternalKind() { }

	internal long get_InternalTicks() { }

	public DateTimeKind get_Kind() { }

	public int get_Millisecond() { }

	public int get_Minute() { }

	public int get_Month() { }

	public static DateTime get_Now() { }

	public int get_Second() { }

	public long get_Ticks() { }

	public TimeSpan get_TimeOfDay() { }

	public static DateTime get_UtcNow() { }

	public int get_Year() { }

	internal void GetDatePart(out int year, out int month, out int day) { }

	private int GetDatePart(int part) { }

	public override int GetHashCode() { }

	internal static long GetSystemTimeAsFileTime() { }

	public TypeCode GetTypeCode() { }

	internal bool IsAmbiguousDaylightSavingTime() { }

	public static bool IsLeapYear(int year) { }

	public static DateTime op_Addition(DateTime d, TimeSpan t) { }

	public static bool op_Equality(DateTime d1, DateTime d2) { }

	public static bool op_GreaterThan(DateTime t1, DateTime t2) { }

	public static bool op_GreaterThanOrEqual(DateTime t1, DateTime t2) { }

	public static bool op_Inequality(DateTime d1, DateTime d2) { }

	public static bool op_LessThan(DateTime t1, DateTime t2) { }

	public static bool op_LessThanOrEqual(DateTime t1, DateTime t2) { }

	public static TimeSpan op_Subtraction(DateTime d1, DateTime d2) { }

	public static DateTime op_Subtraction(DateTime d, TimeSpan t) { }

	public static DateTime Parse(string s, IFormatProvider provider) { }

	public static DateTime Parse(string s) { }

	public static DateTime Parse(string s, IFormatProvider provider, DateTimeStyles styles) { }

	public static DateTime ParseExact(string s, string format, IFormatProvider provider) { }

	public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style) { }

	public static DateTime ParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style) { }

	public static DateTime SpecifyKind(DateTime value, DateTimeKind kind) { }

	public TimeSpan Subtract(DateTime value) { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	private static long TimeToTicks(int hour, int minute, int second) { }

	public long ToBinary() { }

	internal long ToBinaryRaw() { }

	public DateTime ToLocalTime() { }

	internal DateTime ToLocalTime(bool throwOnOverflow) { }

	public string ToShortTimeString() { }

	public string ToString(string format) { }

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider provider) { }

	public DateTime ToUniversalTime() { }

	internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result) { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result) { }

	public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result) { }

	public static bool TryParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style, out DateTime result) { }

}

