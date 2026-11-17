namespace System;

[Flags]
internal enum UnescapeMode : int
{
	CopyOnly = null,
	Escape = null,
	Unescape = null,
	EscapeUnescape = null,
	V1ToStringFlag = null,
	UnescapeAll = null,
	UnescapeAllOrThrow = null,
}

