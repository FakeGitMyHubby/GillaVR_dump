namespace System.Xml;

public class XmlNamespaceManager : T, Action<DeleteGoogleResponse>
{
	[CompilerGenerated]
	private struct <GetNonFileStreamAsync>d__5 : Action<DeleteFilesResponse>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		public Uri uri; //Field offset: 0x20
		public ICredentials credentials; //Field offset: 0x28
		public IWebProxy proxy; //Field offset: 0x30
		public RequestCachePolicy cachePolicy; //Field offset: 0x38
		public XmlDownloadManager <>4__this; //Field offset: 0x40
		private WebRequest <req>5__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<WebResponse> <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private NamespaceDeclaration[] nsdecls; //Field offset: 0x10
	private int lastDecl; //Field offset: 0x18
	private XmlNameTable nameTable; //Field offset: 0x20
	private int scopeId; //Field offset: 0x28
	private Dictionary<string, int> hashTable; //Field offset: 0x30
	private bool useHashtable; //Field offset: 0x38
	private string xml; //Field offset: 0x40
	private string xmlNs; //Field offset: 0x48

	public virtual string DefaultNamespace
	{
		 get { } //Length: 64
	}

	public virtual XmlNameTable NameTable
	{
		 get { } //Length: 8
	}

	internal XmlNamespaceManager() { }

	public XmlNamespaceManager(XmlNameTable nameTable) { }

	public virtual void AddNamespace(string prefix, string uri) { }

	public virtual string get_DefaultNamespace() { }

	public virtual XmlNameTable get_NameTable() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	public virtual string LookupNamespace(string prefix) { }

	private int LookupNamespaceDecl(string prefix) { }

	public virtual string LookupPrefix(string uri) { }

	public virtual bool PopScope() { }

	public virtual void PushScope() { }

	public virtual void RemoveNamespace(string prefix, string uri) { }

}

