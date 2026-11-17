namespace PlayFab.Internal;

public class PlayFabUnityHttp : T, Action<GetPlayerSegmentsResult>
{
	[CompilerGenerated]
	private sealed class <Post>d__12 : T, Action<GetMultiplayerServerDetailsResponse>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CallRequestContainer reqContainer; //Field offset: 0x20
		public PlayFabUnityHttp <>4__this; //Field offset: 0x28
		private UnityWebRequest <www>5__2; //Field offset: 0x30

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
		public <Post>d__12(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <SendScreenTimeEvents>d__17 : Action<GetLeaderboardResult>, T, Action<GetMatchmakingTicketResult>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float secondsBetweenBatches; //Field offset: 0x20
		private WaitForSeconds <delay>5__2; //Field offset: 0x28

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
		public <SendScreenTimeEvents>d__17(int <>1__state) { }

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

	private bool _isInitialized; //Field offset: 0x10
	private readonly int _pendingWwwMessages; //Field offset: 0x14

	public bool IsInitialized
	{
		 get { } //Length: 8
	}

	public PlayFabUnityHttp() { }

	public bool get_IsInitialized() { }

	public int GetPendingMessages() { }

	public void Initialize() { }

	public void MakeApiCall(object reqContainerObj) { }

	public void OnDestroy() { }

	public void OnError(string error, CallRequestContainer reqContainer) { }

	public void OnResponse(string response, CallRequestContainer reqContainer) { }

	[IteratorStateMachine(typeof(<Post>d__12))]
	private IEnumerator Post(CallRequestContainer reqContainer) { }

	[IteratorStateMachine(typeof(<SimpleCallCoroutine>d__10))]
	private static IEnumerator SimpleCallCoroutine(string method, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void Update() { }

}

