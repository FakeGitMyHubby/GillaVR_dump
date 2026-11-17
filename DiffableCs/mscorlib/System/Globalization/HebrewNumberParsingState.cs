namespace System.Globalization;

internal enum HebrewNumberParsingState : int
{
	InvalidHebrewNumber = null,
	NotHebrewDigit = null,
	FoundEndOfHebrewNumber = null,
	ContinueParsing = null,
}

