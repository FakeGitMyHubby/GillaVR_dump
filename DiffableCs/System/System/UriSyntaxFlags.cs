namespace System;

[Flags]
internal enum UriSyntaxFlags : int
{
	None = null,
	MustHaveAuthority = null,
	OptionalAuthority = null,
	MayHaveUserInfo = null,
	MayHavePort = null,
	MayHavePath = null,
	MayHaveQuery = null,
	MayHaveFragment = null,
	AllowEmptyHost = null,
	AllowUncHost = null,
	AllowDnsHost = null,
	AllowIPv4Host = null,
	AllowIPv6Host = null,
	AllowAnInternetHost = null,
	AllowAnyOtherHost = null,
	FileLikeUri = null,
	MailToLikeUri = null,
	V1_UnknownUri = null,
	SimpleUserSyntax = null,
	BuiltInSyntax = null,
	ParserSchemeOnly = null,
	AllowDOSPath = null,
	PathIsRooted = null,
	ConvertPathSlashes = null,
	CompressPath = null,
	CanonicalizeAsFilePath = null,
	UnEscapeDotsAndSlashes = null,
	AllowIdn = null,
	AllowIriParsing = null,
}

