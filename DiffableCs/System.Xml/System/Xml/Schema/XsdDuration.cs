namespace System.Xml.Schema;

internal struct XsdDuration
{
	private struct Parser
	{
		private static int[] Power10; //Field offset: 0x0
		public DateTimeTypeCode typeCode; //Field offset: 0x0
		public int year; //Field offset: 0x4
		public int month; //Field offset: 0x8
		public int day; //Field offset: 0xC
		public int hour; //Field offset: 0x10
		public int minute; //Field offset: 0x14
		public int second; //Field offset: 0x18
		public int fraction; //Field offset: 0x1C
		public XsdDateTimeKind kind; //Field offset: 0x20
		public int zoneHour; //Field offset: 0x24
		public int zoneMinute; //Field offset: 0x28
		private string text; //Field offset: 0x30
		private int length; //Field offset: 0x38

		private static Parser() { }

		public bool Parse(string text, XsdDateTimeFlags kinds) { }

		private bool Parse2Dig(int start, ref int num) { }

		private bool Parse4Dig(int start, ref int num) { }

		private bool ParseChar(int start, char ch) { }

		private bool ParseDate(int start) { }

		private bool ParseTime(ref int start) { }

		private bool ParseTimeAndWhitespace(int start) { }

		private bool ParseTimeAndZoneAndWhitespace(int start) { }

		private bool ParseZoneAndWhitespace(int start) { }

		private static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right) { }

	}

	private enum Parts : int
	{
		HasNone = null,
		HasYears = null,
		HasMonths = null,
		HasDays = null,
		HasHours = null,
		HasMinutes = null,
		HasSeconds = null,
	}

	private int years; //Field offset: 0x0
	private int months; //Field offset: 0x4
	private int days; //Field offset: 0x8
	private int hours; //Field offset: 0xC
	private int minutes; //Field offset: 0x10
	private int seconds; //Field offset: 0x14
	private uint nanoseconds; //Field offset: 0x18

	public int Days
	{
		 get { } //Length: 8
	}

	public int Hours
	{
		 get { } //Length: 8
	}

	public bool IsNegative
	{
		 get { } //Length: 12
	}

	public int Minutes
	{
		 get { } //Length: 8
	}

	public int Months
	{
		 get { } //Length: 8
	}

	public int Nanoseconds
	{
		 get { } //Length: 12
	}

	public int Seconds
	{
		 get { } //Length: 8
	}

	public int Years
	{
		 get { } //Length: 8
	}

	public XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds) { }

	public XsdDuration(TimeSpan timeSpan) { }

	public XsdDuration(TimeSpan timeSpan, DurationType durationType) { }

	public XsdDuration(string s) { }

	public XsdDuration(string s, DurationType durationType) { }

	public int get_Days() { }

	public int get_Hours() { }

	public bool get_IsNegative() { }

	public int get_Minutes() { }

	public int get_Months() { }

	public int get_Nanoseconds() { }

	public int get_Seconds() { }

	public int get_Years() { }

	public override string ToString() { }

	internal string ToString(DurationType durationType) { }

	public TimeSpan ToTimeSpan() { }

	public TimeSpan ToTimeSpan(DurationType durationType) { }

	internal static Exception TryParse(string s, DurationType durationType, out XsdDuration result) { }

	internal static Exception TryParse(string s, out XsdDuration result) { }

	private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits) { }

	internal Exception TryToTimeSpan(out TimeSpan result) { }

	internal Exception TryToTimeSpan(DurationType durationType, out TimeSpan result) { }

}

