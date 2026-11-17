namespace System.Runtime.Serialization.Formatters.Binary;

internal enum InternalParseTypeE : int
{
	Empty = null,
	SerializedStreamHeader = null,
	Object = null,
	Member = null,
	ObjectEnd = null,
	MemberEnd = null,
	Headers = null,
	HeadersEnd = null,
	SerializedStreamHeaderEnd = null,
	Envelope = null,
	EnvelopeEnd = null,
	Body = null,
	BodyEnd = null,
}

