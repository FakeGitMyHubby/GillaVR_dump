namespace System;

internal enum ParsingError : int
{
	None = null,
	BadFormat = null,
	BadScheme = null,
	BadAuthority = null,
	EmptyUriString = null,
	LastRelativeUriOkErrIndex = null,
	SchemeLimit = null,
	SizeLimit = null,
	MustRootedPath = null,
	BadHostName = null,
	NonEmptyHost = null,
	BadPort = null,
	BadAuthorityTerminator = null,
	CannotCreateRelative = null,
}

