namespace System.Xml.Schema;

[Flags]
internal enum RestrictionFlags : int
{
	Length = null,
	MinLength = null,
	MaxLength = null,
	Pattern = null,
	Enumeration = null,
	WhiteSpace = null,
	MaxInclusive = null,
	MaxExclusive = null,
	MinInclusive = null,
	MinExclusive = null,
	TotalDigits = null,
	FractionDigits = null,
}

