namespace System;

[Flags]
internal enum ParseFlags : int
{
	HaveYear = null,
	HaveMonth = null,
	HaveDay = null,
	HaveHour = null,
	HaveMinute = null,
	HaveSecond = null,
	HaveTime = null,
	HaveDate = null,
	TimeZoneUsed = null,
	TimeZoneUtc = null,
	ParsedMonthName = null,
	CaptureOffset = null,
	YearDefault = null,
	Rfc1123Pattern = null,
	UtcSortPattern = null,
}

