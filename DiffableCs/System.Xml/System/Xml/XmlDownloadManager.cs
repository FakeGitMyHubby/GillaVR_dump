namespace System.Xml;

internal class XmlDownloadManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Uri uri; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal Stream <GetStreamAsync>b__0() { }

	}

	private class ParseElementOnlyContent_LocalFrame
	{
		public int startParenEntityId; //Field offset: 0x10
		public Token parsingSchema; //Field offset: 0x14

		public ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam) { }

	}

	private Hashtable connections; //Field offset: 0x10

	public XmlDownloadManager() { }

	private Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[AsyncStateMachine(typeof(<GetNonFileStreamAsync>d__5))]
	private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	internal void Remove(string host) { }

}

