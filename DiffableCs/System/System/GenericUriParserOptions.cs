namespace System;

[Flags]
public enum GenericUriParserOptions : int
{
	Default = null,
	GenericAuthority = null,
	AllowEmptyAuthority = null,
	NoUserInfo = null,
	NoPort = null,
	NoQuery = null,
	NoFragment = null,
	DontConvertPathBackslashes = null,
	DontCompressPath = null,
	DontUnescapePathDotsAndSlashes = null,
	Idn = null,
	IriParsing = null,
}

