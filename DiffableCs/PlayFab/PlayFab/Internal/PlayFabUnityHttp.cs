namespace PlayFab.Internal;

public class PlayFabUnityHttp : IObserver<TValue>, T
{
	private sealed class <Post>d__12 : IObserver<T>, T, IObserver<TValue>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CallRequestContainer reqContainer; //Field offset: 0x20
		public PlayFabUnityHttp <>4__this; //Field offset: 0x28
		private UnityWebRequest <www>5__2; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Post>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <SendScreenTimeEvents>d__17 : T, IObservable<InputEventPtr>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float secondsBetweenBatches; //Field offset: 0x20
		private WaitForSeconds <delay>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SendScreenTimeEvents>d__17(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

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

	private IEnumerator Post(CallRequestContainer reqContainer) { }

	private static IEnumerator SimpleCallCoroutine(string method, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void Update() { }

}

