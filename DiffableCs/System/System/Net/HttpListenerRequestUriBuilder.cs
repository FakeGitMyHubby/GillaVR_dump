namespace System.Net;

internal sealed class HttpListenerRequestUriBuilder
{
	private class CredentialEnumerator : IEquatable<T>
	{
		private CredentialCache m_cache; //Field offset: 0x10
		private ICredentials[] m_array; //Field offset: 0x18
		private int m_index; //Field offset: 0x20
		private int m_version; //Field offset: 0x24

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 176
		}

		internal CredentialEnumerator(CredentialCache cache, Hashtable table, Hashtable hostTable, int version) { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private enum ParsingResult : int
	{
		Success = null,
		InvalidString = null,
		EncodingError = null,
	}

	private static readonly bool useCookedRequestUrl; //Field offset: 0x0
	private static readonly Encoding utf8Encoding; //Field offset: 0x8
	private static readonly Encoding ansiEncoding; //Field offset: 0x10
	private readonly string rawUri; //Field offset: 0x10
	private readonly string cookedUriScheme; //Field offset: 0x18
	private readonly string cookedUriHost; //Field offset: 0x20
	private readonly string cookedUriPath; //Field offset: 0x28
	private readonly string cookedUriQuery; //Field offset: 0x30
	private StringBuilder requestUriString; //Field offset: 0x38
	private List<byte> rawOctets; //Field offset: 0x40
	private string rawPath; //Field offset: 0x48
	private Uri requestUri; //Field offset: 0x50

	private static HttpListenerRequestUriBuilder() { }

	private HttpListenerRequestUriBuilder(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery) { }

	private bool AddPercentEncodedOctetToRawOctetsList(Encoding encoding, string escapedCharacter) { }

	private static string AddSlashToAsteriskOnlyPath(string path) { }

	private static void AppendOctetsPercentEncoded(StringBuilder target, IEnumerable<byte> octets) { }

	private bool AppendUnicodeCodePointValuePercentEncoded(string codePoint) { }

	private Uri Build() { }

	private void BuildRequestUriUsingCookedPath() { }

	private void BuildRequestUriUsingRawPath() { }

	private ParsingResult BuildRequestUriUsingRawPath(Encoding encoding) { }

	private bool EmptyDecodeAndAppendRawOctetsList(Encoding encoding) { }

	private static Encoding GetEncoding(EncodingType type) { }

	private static string GetOctetsAsString(IEnumerable<byte> octets) { }

	private static string GetPath(string uriString) { }

	public static Uri GetRequestUri(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery) { }

	private void LogWarning(string methodName, string message, object[] args) { }

	private ParsingResult ParseRawPath(Encoding encoding) { }

}

