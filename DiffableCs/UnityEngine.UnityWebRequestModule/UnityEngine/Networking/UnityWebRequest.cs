namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
public class UnityWebRequest : IEquatable<AnimationClipPlayable>
{
	internal static class BindingsMarshaller
	{

		public static UnityWebRequestAsyncOperation ConvertToManaged(nint ptr) { }

	}

	public enum Result : int
	{
		InProgress = null,
		Success = null,
		ConnectionError = null,
		ProtocolError = null,
		DataProcessingError = null,
	}

	internal enum UnityWebRequestError : int
	{
		OK = null,
		OKCached = null,
		Unknown = null,
		SDKError = null,
		UnsupportedProtocol = null,
		MalformattedUrl = null,
		CannotResolveProxy = null,
		CannotResolveHost = null,
		CannotConnectToHost = null,
		AccessDenied = null,
		GenericHttpError = null,
		WriteError = null,
		ReadError = null,
		OutOfMemory = null,
		Timeout = null,
		HTTPPostError = null,
		SSLCannotConnect = null,
		Aborted = null,
		TooManyRedirects = null,
		ReceivedNoData = null,
		SSLNotSupported = null,
		FailedToSendData = null,
		FailedToReceiveData = null,
		SSLCertificateError = null,
		SSLCipherNotAvailable = null,
		SSLCACertError = null,
		UnrecognizedContentEncoding = null,
		LoginFailed = null,
		SSLShutdownFailed = null,
		RedirectLimitInvalid = null,
		InvalidRedirect = null,
		CannotModifyRequest = null,
		HeaderNameContainsInvalidCharacters = null,
		HeaderValueContainsInvalidCharacters = null,
		CannotOverrideSystemHeaders = null,
		AlreadySent = null,
		InvalidMethod = null,
		NotImplemented = null,
		NoInternetConnection = null,
		DataProcessingError = null,
		InsecureConnectionNotAllowed = null,
	}

	internal enum UnityWebRequestMethod : int
	{
		Get = null,
		Post = null,
		Put = null,
		Head = null,
		Custom = null,
	}

	internal nint m_Ptr; //Field offset: 0x10
	internal DownloadHandler m_DownloadHandler; //Field offset: 0x18
	internal UploadHandler m_UploadHandler; //Field offset: 0x20
	internal CertificateHandler m_CertificateHandler; //Field offset: 0x28
	internal Uri m_Uri; //Field offset: 0x30
	[CompilerGenerated]
	private bool <disposeCertificateHandlerOnDispose>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <disposeDownloadHandlerOnDispose>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	private bool <disposeUploadHandlerOnDispose>k__BackingField; //Field offset: 0x3A

	public CertificateHandler certificateHandler
	{
		 get { } //Length: 8
	}

	public bool disposeCertificateHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool disposeDownloadHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool disposeUploadHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DownloadHandler downloadHandler
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public string error
	{
		 get { } //Length: 192
	}

	public bool isModifiable
	{
		[NativeMethod("IsModifiable")]
		 get { } //Length: 80
	}

	public string method
	{
		 set { } //Length: 392
	}

	public long responseCode
	{
		 get { } //Length: 80
	}

	public Result result
	{
		[NativeMethod("GetResult")]
		 get { } //Length: 80
	}

	public int timeout
	{
		 set { } //Length: 268
	}

	public UploadHandler uploadHandler
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public string url
	{
		 set { } //Length: 136
	}

	public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	public UnityWebRequest(string url, string method) { }

	public UnityWebRequest(string url) { }

	[NativeMethod(IsThreadSafe = True)]
	public void Abort() { }

	private static void Abort_Injected(nint _unity_self) { }

	[NativeMethod(ThrowsException = True)]
	internal UnityWebRequestAsyncOperation BeginWebRequest() { }

	private static nint BeginWebRequest_Injected(nint _unity_self) { }

	[NativeMethod(ThrowsException = True)]
	internal static nint Create() { }

	public void Dispose() { }

	private void DisposeHandlers() { }

	protected override void Finalize() { }

	public static UnityWebRequest Get(string uri) { }

	public CertificateHandler get_certificateHandler() { }

	[CompilerGenerated]
	public bool get_disposeCertificateHandlerOnDispose() { }

	[CompilerGenerated]
	public bool get_disposeDownloadHandlerOnDispose() { }

	[CompilerGenerated]
	public bool get_disposeUploadHandlerOnDispose() { }

	public DownloadHandler get_downloadHandler() { }

	public string get_error() { }

	[NativeMethod("IsModifiable")]
	public bool get_isModifiable() { }

	private static bool get_isModifiable_Injected(nint _unity_self) { }

	public long get_responseCode() { }

	private static long get_responseCode_Injected(nint _unity_self) { }

	[NativeMethod("GetResult")]
	public Result get_result() { }

	private static Result get_result_Injected(nint _unity_self) { }

	public UploadHandler get_uploadHandler() { }

	private UnityWebRequestError GetError() { }

	private static UnityWebRequestError GetError_Injected(nint _unity_self) { }

	[VisibleToOtherModules]
	internal static string GetHTTPStatusString(long responseCode) { }

	private static void GetHTTPStatusString_Injected(long responseCode, out ManagedSpanWrapper ret) { }

	public string GetResponseHeader(string name) { }

	private static void GetResponseHeader_Injected(nint _unity_self, ref ManagedSpanWrapper name, out ManagedSpanWrapper ret) { }

	[NativeConditional("ENABLE_UNITYWEBREQUEST")]
	[NativeMethod(IsThreadSafe = True)]
	private static string GetWebErrorString(UnityWebRequestError err) { }

	private static void GetWebErrorString_Injected(UnityWebRequestError err, out ManagedSpanWrapper ret) { }

	internal void InternalDestroy() { }

	internal void InternalSetCustomMethod(string customMethodName) { }

	private void InternalSetDefaults() { }

	internal void InternalSetMethod(UnityWebRequestMethod methodType) { }

	[NativeMethod("SetRequestHeader")]
	internal UnityWebRequestError InternalSetRequestHeader(string name, string value) { }

	private static UnityWebRequestError InternalSetRequestHeader_Injected(nint _unity_self, ref ManagedSpanWrapper name, ref ManagedSpanWrapper value) { }

	private void InternalSetUrl(string url) { }

	public static UnityWebRequest Put(string uri, byte[] bodyData) { }

	[NativeMethod(IsThreadSafe = True)]
	private void Release() { }

	private static void Release_Injected(nint _unity_self) { }

	public UnityWebRequestAsyncOperation SendWebRequest() { }

	[CompilerGenerated]
	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	public void set_disposeUploadHandlerOnDispose(bool value) { }

	public void set_downloadHandler(DownloadHandler value) { }

	public void set_method(string value) { }

	public void set_timeout(int value) { }

	public void set_uploadHandler(UploadHandler value) { }

	public void set_url(string value) { }

	private UnityWebRequestError SetCustomMethod(string customMethodName) { }

	private static UnityWebRequestError SetCustomMethod_Injected(nint _unity_self, ref ManagedSpanWrapper customMethodName) { }

	private UnityWebRequestError SetDownloadHandler(DownloadHandler dh) { }

	private static UnityWebRequestError SetDownloadHandler_Injected(nint _unity_self, nint dh) { }

	private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType) { }

	private static UnityWebRequestError SetMethod_Injected(nint _unity_self, UnityWebRequestMethod methodType) { }

	public void SetRequestHeader(string name, string value) { }

	private UnityWebRequestError SetTimeoutMsec(int timeout) { }

	private static UnityWebRequestError SetTimeoutMsec_Injected(nint _unity_self, int timeout) { }

	private UnityWebRequestError SetUploadHandler(UploadHandler uh) { }

	private static UnityWebRequestError SetUploadHandler_Injected(nint _unity_self, nint uh) { }

	private UnityWebRequestError SetUrl(string url) { }

	private static UnityWebRequestError SetUrl_Injected(nint _unity_self, ref ManagedSpanWrapper url) { }

}

