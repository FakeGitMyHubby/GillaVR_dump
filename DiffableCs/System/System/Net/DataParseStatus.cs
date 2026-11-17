namespace System.Net;

internal enum DataParseStatus : int
{
	NeedMoreData = null,
	ContinueParsing = null,
	Done = null,
	Invalid = null,
	DataTooBig = null,
}

