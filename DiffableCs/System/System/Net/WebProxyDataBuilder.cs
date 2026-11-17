namespace System.Net;

internal abstract class WebProxyDataBuilder
{
	private const char addressListDelimiter = null; //Field offset: 0x0
	private const char addressListSchemeValueDelimiter = null; //Field offset: 0x0
	private const char bypassListDelimiter = null; //Field offset: 0x0
	private const string regexReserved = null; //Field offset: 0x0
	private WebProxyData m_Result; //Field offset: 0x10

	protected WebProxyDataBuilder() { }

	public WebProxyData Build() { }

	protected abstract void BuildInternal() { }

	private static string BypassStringEscape(string rawString) { }

	private static string ConvertRegexReservedChars(string rawString) { }

	private static FormatException CreateInvalidProxyStringException(string originalProxyString) { }

	private static ArrayList ParseBypassList(string bypassListString, out bool bypassOnLocal) { }

	private static Hashtable ParseProtocolProxies(string proxyListString) { }

	private static Uri ParseProxyUri(string proxyString) { }

	protected void SetAutoDetectSettings(bool value) { }

	protected void SetAutoProxyUrl(string autoConfigUrl) { }

	protected void SetProxyAndBypassList(string addressString, string bypassListString) { }

}

