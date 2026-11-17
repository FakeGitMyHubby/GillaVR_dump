namespace System.Net;

internal enum WebParseErrorCode : int
{
	Generic = null,
	InvalidHeaderName = null,
	InvalidContentLength = null,
	IncompleteHeaderLine = null,
	CrLfError = null,
	InvalidChunkFormat = null,
	UnexpectedServerResponse = null,
}

