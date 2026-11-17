namespace System;

[Flags]
public enum UriComponents : int
{
	Scheme = null,
	UserInfo = null,
	Host = null,
	Port = null,
	Path = null,
	Query = null,
	Fragment = null,
	StrongPort = null,
	NormalizedHost = null,
	KeepDelimiter = null,
	SerializationInfoString = null,
	AbsoluteUri = null,
	HostAndPort = null,
	StrongAuthority = null,
	SchemeAndServer = null,
	HttpRequestUrl = null,
	PathAndQuery = null,
}

