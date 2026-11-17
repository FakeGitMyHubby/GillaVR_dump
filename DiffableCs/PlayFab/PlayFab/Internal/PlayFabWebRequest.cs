namespace PlayFab.Internal;

public class PlayFabWebRequest : T, Action<GetPlayerStatisticVersionsResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		public string fullUrl; //Field offset: 0x18
		public Action<byte[]> successCallback; //Field offset: 0x20
		public Action<string> errorCallback; //Field offset: 0x28

		public <>c__DisplayClass21_0() { }

		internal void <SimpleGetCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		public string fullUrl; //Field offset: 0x18
		public byte[] payload; //Field offset: 0x20
		public Action<byte[]> successCallback; //Field offset: 0x28
		public Action<string> errorCallback; //Field offset: 0x30

		public <>c__DisplayClass22_0() { }

		internal void <SimplePutCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public PlayFabWebRequest <>4__this; //Field offset: 0x10
		public string fullUrl; //Field offset: 0x18
		public byte[] payload; //Field offset: 0x20
		public Action<byte[]> successCallback; //Field offset: 0x28
		public Action<string> errorCallback; //Field offset: 0x30

		public <>c__DisplayClass23_0() { }

		internal void <SimplePostCall>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public CallRequestContainer reqContainer; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal void <QueueRequestError>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <SimpleCallCoroutine>d__10 : Action<GetObjectsResponse>, T, Action<GetPSNResponse>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public byte[] payload; //Field offset: 0x20
		public string fullUrl; //Field offset: 0x28
		public Action<string> errorCallback; //Field offset: 0x30
		public Action<byte[]> successCallback; //Field offset: 0x38
		public string method; //Field offset: 0x40
		private UnityWebRequest <www>5__2; //Field offset: 0x48

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <SimpleCallCoroutine>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static readonly Queue<Action> ResultQueueTransferThread; //Field offset: 0x0
	private static readonly Queue<Action> ResultQueueMainThread; //Field offset: 0x8
	private static readonly List<CallRequestContainer> ActiveRequests; //Field offset: 0x10
	private static bool certValidationSet; //Field offset: 0x18
	private static Thread _requestQueueThread; //Field offset: 0x20
	private static readonly object _ThreadLock; //Field offset: 0x28
	private static readonly TimeSpan ThreadKillTimeout; //Field offset: 0x30
	private static DateTime _threadKillTime; //Field offset: 0x38
	private static bool _isApplicationPlaying; //Field offset: 0x40
	private static int _activeCallCount; //Field offset: 0x44
	private static string _unityVersion; //Field offset: 0x48
	private bool _isInitialized; //Field offset: 0x10

	public static RemoteCertificateValidationCallback CustomCertValidationHook
	{
		 set { } //Length: 144
	}

	public bool IsInitialized
	{
		 get { } //Length: 8
	}

	private static PlayFabWebRequest() { }

	public PlayFabWebRequest() { }

	private static bool AcceptAllCertifications(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	private static void ActivateThreadWorker() { }

	public bool get_IsInitialized() { }

	public int GetPendingMessages() { }

	public void Initialize() { }

	public void MakeApiCall(object reqContainerObj) { }

	public void OnDestroy() { }

	private static void Post(CallRequestContainer reqContainer) { }

	private static void ProcessHttpResponse(CallRequestContainer reqContainer) { }

	private static void ProcessJsonResponse(CallRequestContainer reqContainer) { }

	private static void QueueRequestError(CallRequestContainer reqContainer) { }

	private static string ResponseToString(WebResponse webResponse) { }

	public static void set_CustomCertValidationHook(RemoteCertificateValidationCallback value) { }

	private void SetupCertificates() { }

	public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback) { }

	private void SimpleHttpsWorker(string httpMethod, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public static void SkipCertificateValidation() { }

	public void Update() { }

	private static void WorkerThreadMainLoop() { }

}

