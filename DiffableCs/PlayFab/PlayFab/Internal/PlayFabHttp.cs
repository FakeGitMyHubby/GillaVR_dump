namespace PlayFab.Internal;

public class PlayFabHttp
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0`1
	{
		public CallRequestContainer reqContainer; //Field offset: 0x0
		public ISerializerPlugin serializer; //Field offset: 0x0
		public Action<TResult> resultCallback; //Field offset: 0x0

		public <>c__DisplayClass23_0`1() { }

		internal void <_MakeApiCall>b__0() { }

		internal void <_MakeApiCall>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <RegisterLogger>d__23 : Action<GetLeaderboardAroundPlayerResult>, T, Action<GetLeaderboardDefinitionResponse>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayFabLoggerBase <>4__this; //Field offset: 0x20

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
		public <RegisterLogger>d__23(int <>1__state) { }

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

	public delegate ApiProcessErrorEvent
	{

		public ApiProcessErrorEvent(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(PlayFabRequestCommon request, PlayFabError error, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(PlayFabRequestCommon request, PlayFabError error) { }

	}

	public delegate ApiProcessingEvent`1
	{

		public ApiProcessingEvent`1(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(TEventArgs e, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(TEventArgs e) { }

	}

	private static List<CallRequestContainer> _apiCallQueue; //Field offset: 0x0
	private const float delayBetweenBatches = null; //Field offset: 0x0
	[CompilerGenerated]
	private static ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler; //Field offset: 0x8
	[CompilerGenerated]
	private static ApiProcessErrorEvent ApiProcessingErrorEventHandler; //Field offset: 0x10
	public static readonly Dictionary<string, string> GlobalHeaderInjection; //Field offset: 0x18
	private static IPlayFabLogger _logger; //Field offset: 0x20
	private static IScreenTimeTracker screenTimeTracker; //Field offset: 0x28
	private readonly Queue<IEnumerator> _injectedCoroutines; //Field offset: 0x28
	private readonly Queue<Action> _injectedAction; //Field offset: 0x30

	public static event ApiProcessErrorEvent ApiProcessingErrorEventHandler
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	private static void _MakeApiCall(string apiEndpoint, string fullUrl, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData, Dictionary<string, string> extraHeaders, bool allowQueueing, PlayFabAuthenticationContext authenticationContext, PlayFabApiSettings apiSettings, IPlayFabInstanceApi instanceApi) { }

	private static PlayFabHttp() { }

	public PlayFabHttp() { }

	[CompilerGenerated]
	public static void add_ApiProcessingErrorEventHandler(ApiProcessErrorEvent value) { }

	[CompilerGenerated]
	public static void add_ApiProcessingEventHandler(ApiProcessingEvent<ApiProcessingEventArgs> value) { }

	public static void ClearAllEvents() { }

	protected internal static PlayFabError GeneratePlayFabError(string apiEndpoint, string json, object customData) { }

	public static int GetPendingMessages() { }

	public static void InitializeHttp() { }

	public static void InitializeLogger(IPlayFabLogger setLogger = null) { }

	public static void InitializeScreenTimeTracker(string entityId, string entityType, string playFabUserId) { }

	public void InjectInUnityThread(Action action) { }

	public void InjectInUnityThread(IEnumerator x) { }

	protected internal static void MakeApiCall(string apiEndpoint, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) { }

	protected internal static void MakeApiCallWithFullUri(string fullUri, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) { }

	public void OnApplicationFocus(bool isFocused) { }

	public void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void OnPlayFabApiResult(CallRequestContainer reqContainer) { }

	[CompilerGenerated]
	public static void remove_ApiProcessingErrorEventHandler(ApiProcessErrorEvent value) { }

	[CompilerGenerated]
	public static void remove_ApiProcessingEventHandler(ApiProcessingEvent<ApiProcessingEventArgs> value) { }

	protected internal static void SendErrorEvent(PlayFabRequestCommon request, PlayFabError error) { }

	protected internal static void SendEvent(string apiEndpoint, PlayFabRequestCommon request, PlayFabResultCommon result, ApiProcessingEventType eventType) { }

	[IteratorStateMachine(typeof(<SendScreenTimeEvents>d__17))]
	private static IEnumerator SendScreenTimeEvents(float secondsBetweenBatches) { }

	public static void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public static void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public static void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	private void Update() { }

}

