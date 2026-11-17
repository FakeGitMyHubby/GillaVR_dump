namespace System.Net;

internal enum BufferType : int
{
	Empty = null,
	Data = null,
	Token = null,
	Parameters = null,
	Missing = null,
	Extra = null,
	Trailer = null,
	Header = null,
	Padding = null,
	Stream = null,
	ChannelBindings = null,
	TargetHost = null,
	ReadOnlyFlag = null,
	ReadOnlyWithChecksum = null,
}

