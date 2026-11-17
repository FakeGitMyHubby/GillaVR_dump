namespace System.Net;

public abstract class WebRequest : MarshalByRefObject, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public WindowsIdentity currentUser; //Field offset: 0x10
		public WebRequest <>4__this; //Field offset: 0x18

		public <>c__DisplayClass78_0() { }

		internal Task<Stream> <GetRequestStreamAsync>b__1() { }

	}

	internal class DesignerWebRequestCreate : T4
	{

		public DesignerWebRequestCreate() { }

		public WebRequest Create(Uri uri) { }

	}

	private enum RfcChar : byte
	{
		High = null,
		Reg = null,
		Ctl = null,
		CR = null,
		LF = null,
		WS = null,
		Colon = null,
		Delim = null,
	}

	internal class WebProxyWrapper : WebProxyWrapperOpaque
	{

		internal WebProxy WebProxy
		{
			 get { } //Length: 8
		}

		internal WebProxyWrapper(WebProxy webProxy) { }

		internal WebProxy get_WebProxy() { }

	}

	internal class WebProxyWrapperOpaque : T, T4
	{
		protected readonly WebProxy webProxy; //Field offset: 0x10

		public ICredentials Credentials
		{
			 get { } //Length: 24
			 set { } //Length: 24
		}

		internal WebProxyWrapperOpaque(WebProxy webProxy) { }

		public ICredentials get_Credentials() { }

		public ProxyChain GetProxies(Uri destination) { }

		public Uri GetProxy(Uri destination) { }

		public bool IsBypassed(Uri host) { }

		public void set_Credentials(ICredentials value) { }

	}

	internal const int DefaultTimeout = null; //Field offset: 0x0
	private static ArrayList s_PrefixList; //Field offset: 0x0
	private static object s_InternalSyncObject; //Field offset: 0x8
	private static Queue s_DefaultTimerQueue; //Field offset: 0x10
	private static DesignerWebRequestCreate webRequestCreate; //Field offset: 0x18
	private static IWebProxy s_DefaultWebProxy; //Field offset: 0x20
	private static bool s_DefaultWebProxyInitialized; //Field offset: 0x28
	private AuthenticationLevel m_AuthenticationLevel; //Field offset: 0x18
	private TokenImpersonationLevel m_ImpersonationLevel; //Field offset: 0x1C
	private RequestCachePolicy m_CachePolicy; //Field offset: 0x20
	private RequestCacheProtocol m_CacheProtocol; //Field offset: 0x28
	private RequestCacheBinding m_CacheBinding; //Field offset: 0x30

	public AuthenticationLevel AuthenticationLevel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual RequestCachePolicy CachePolicy
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	internal RequestCacheProtocol CacheProtocol
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual string ConnectionGroupName
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual long ContentLength
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual string ContentType
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	[EditorBrowsable(1)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public virtual IWebRequestCreate CreatorInstance
	{
		 get { } //Length: 88
	}

	public virtual ICredentials Credentials
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public static RequestCachePolicy DefaultCachePolicy
	{
		 get { } //Length: 120
		 set { } //Length: 208
	}

	internal static Queue DefaultTimerQueue
	{
		 get { } //Length: 88
	}

	public static IWebProxy DefaultWebProxy
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public TokenImpersonationLevel ImpersonationLevel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal static IWebProxy InternalDefaultWebProxy
	{
		 get { } //Length: 504
		 set { } //Length: 440
	}

	private static object InternalSyncObject
	{
		 get { } //Length: 204
	}

	public virtual string Method
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual bool PreAuthenticate
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	internal static ArrayList PrefixList
	{
		 get { } //Length: 460
		 set { } //Length: 108
	}

	public virtual IWebProxy Proxy
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual Uri RequestUri
	{
		 get { } //Length: 36
	}

	public virtual int Timeout
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual bool UseDefaultCredentials
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	private static WebRequest() { }

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	protected WebRequest() { }

	[CompilerGenerated]
	private Task<Stream> <GetRequestStreamAsync>b__78_0() { }

	[CompilerGenerated]
	private Task<WebResponse> <GetResponseAsync>b__79_0() { }

	public virtual void Abort() { }

	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	public static WebRequest Create(Uri requestUri) { }

	private static WebRequest Create(Uri requestUri, bool useUriBase) { }

	public static WebRequest Create(string requestUriString) { }

	public static WebRequest CreateDefault(Uri requestUri) { }

	public static HttpWebRequest CreateHttp(string requestUriString) { }

	public static HttpWebRequest CreateHttp(Uri requestUri) { }

	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	public AuthenticationLevel get_AuthenticationLevel() { }

	public virtual RequestCachePolicy get_CachePolicy() { }

	internal RequestCacheProtocol get_CacheProtocol() { }

	public virtual string get_ConnectionGroupName() { }

	public virtual long get_ContentLength() { }

	public virtual string get_ContentType() { }

	public virtual IWebRequestCreate get_CreatorInstance() { }

	public virtual ICredentials get_Credentials() { }

	public static RequestCachePolicy get_DefaultCachePolicy() { }

	internal static Queue get_DefaultTimerQueue() { }

	public static IWebProxy get_DefaultWebProxy() { }

	public virtual WebHeaderCollection get_Headers() { }

	public TokenImpersonationLevel get_ImpersonationLevel() { }

	internal static IWebProxy get_InternalDefaultWebProxy() { }

	private static object get_InternalSyncObject() { }

	public virtual string get_Method() { }

	public virtual bool get_PreAuthenticate() { }

	internal static ArrayList get_PrefixList() { }

	public virtual IWebProxy get_Proxy() { }

	public virtual Uri get_RequestUri() { }

	public virtual int get_Timeout() { }

	public virtual bool get_UseDefaultCredentials() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual Stream GetRequestStream() { }

	public virtual Task<Stream> GetRequestStreamAsync() { }

	public virtual WebResponse GetResponse() { }

	public virtual Task<WebResponse> GetResponseAsync() { }

	public static IWebProxy GetSystemWebProxy() { }

	internal static IWebProxy InternalGetSystemWebProxy() { }

	private void InternalSetCachePolicy(RequestCachePolicy policy) { }

	private static ArrayList PopulatePrefixList() { }

	[EditorBrowsable(1)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public static void RegisterPortableWebRequestCreator(IWebRequestCreate creator) { }

	public static bool RegisterPrefix(string prefix, IWebRequestCreate creator) { }

	private WindowsIdentity SafeCaptureIdenity() { }

	public void set_AuthenticationLevel(AuthenticationLevel value) { }

	public virtual void set_CachePolicy(RequestCachePolicy value) { }

	internal void set_CacheProtocol(RequestCacheProtocol value) { }

	public virtual void set_ConnectionGroupName(string value) { }

	public virtual void set_ContentLength(long value) { }

	public virtual void set_ContentType(string value) { }

	public virtual void set_Credentials(ICredentials value) { }

	public static void set_DefaultCachePolicy(RequestCachePolicy value) { }

	public static void set_DefaultWebProxy(IWebProxy value) { }

	public virtual void set_Headers(WebHeaderCollection value) { }

	public void set_ImpersonationLevel(TokenImpersonationLevel value) { }

	internal static void set_InternalDefaultWebProxy(IWebProxy value) { }

	public virtual void set_Method(string value) { }

	public virtual void set_PreAuthenticate(bool value) { }

	internal static void set_PrefixList(ArrayList value) { }

	public virtual void set_Proxy(IWebProxy value) { }

	public virtual void set_Timeout(int value) { }

	public virtual void set_UseDefaultCredentials(bool value) { }

	internal void SetupCacheProtocol(Uri uri) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

