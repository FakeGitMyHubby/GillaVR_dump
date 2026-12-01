namespace System.Net;

internal class NetConfig : IEquatable<T>
{
	internal bool ipv6Enabled; //Field offset: 0x10
	internal int MaxResponseHeadersLength; //Field offset: 0x14

	internal NetConfig() { }

	private object System.ICloneable.Clone() { }

}

