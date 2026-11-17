namespace System.Net;

public class CredentialCache : T4, T, T4
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass218_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<byte[]> tcs; //Field offset: 0x18
		public UploadValuesCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass218_0() { }

		internal void <UploadValuesTaskAsync>b__0(object sender, UploadValuesCompletedEventArgs e) { }

	}

	private Hashtable cache; //Field offset: 0x10
	private Hashtable cacheForHosts; //Field offset: 0x18
	internal int m_version; //Field offset: 0x20
	private int m_NumbDefaultCredInCache; //Field offset: 0x24

	public static ICredentials DefaultCredentials
	{
		 get { } //Length: 88
	}

	public static NetworkCredential DefaultNetworkCredentials
	{
		 get { } //Length: 88
	}

	internal bool IsDefaultInCache
	{
		 get { } //Length: 16
	}

	public CredentialCache() { }

	public void Add(Uri uriPrefix, string authType, NetworkCredential cred) { }

	public void Add(string host, int port, string authenticationType, NetworkCredential credential) { }

	public static ICredentials get_DefaultCredentials() { }

	public static NetworkCredential get_DefaultNetworkCredentials() { }

	internal bool get_IsDefaultInCache() { }

	public NetworkCredential GetCredential(Uri uriPrefix, string authType) { }

	public NetworkCredential GetCredential(string host, int port, string authenticationType) { }

	public IEnumerator GetEnumerator() { }

	public void Remove(Uri uriPrefix, string authType) { }

	public void Remove(string host, int port, string authenticationType) { }

}

