namespace System;

internal enum ParseFailureKind : int
{
	None = null,
	ArgumentNull = null,
	Format = null,
	FormatWithParameter = null,
	FormatWithOriginalDateTime = null,
	FormatWithFormatSpecifier = null,
	FormatWithOriginalDateTimeAndParameter = null,
	FormatBadDateTimeCalendar = null,
}

