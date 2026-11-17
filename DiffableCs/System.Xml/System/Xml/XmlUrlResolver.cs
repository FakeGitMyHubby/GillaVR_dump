namespace System.Xml;

public class XmlUrlResolver : XmlResolver
{
	private delegate HashCodeOfStringDelegate
	{

		public HashCodeOfStringDelegate(object object, nint method) { }

		public virtual int Invoke(string s, int sLen, long additionalEntropy) { }

	}

	private static object s_DownloadManager; //Field offset: 0x0
	private ICredentials _credentials; //Field offset: 0x10
	private IWebProxy _proxy; //Field offset: 0x18
	private RequestCachePolicy _cachePolicy; //Field offset: 0x20

	private static XmlDownloadManager DownloadManager
	{
		 get { } //Length: 204
	}

	public XmlUrlResolver() { }

	private static XmlDownloadManager get_DownloadManager() { }

	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	[AsyncStateMachine(typeof(<GetEntityAsync>d__15))]
	public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	public override Uri ResolveUri(Uri baseUri, string relativeUri) { }

}

