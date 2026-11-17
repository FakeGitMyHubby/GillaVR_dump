namespace Oculus.Platform;

public static class Callback
{
	[CompilerGenerated]
	private struct <InitAsync>d__5 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<HorizonStatus> <>t__builder; //Field offset: 0x8
		public string AppID; //Field offset: 0x20
		private TaskAwaiter<HorizonStatus> <>u__1; //Field offset: 0x28
		private TaskAwaiter <>u__2; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class RequestCallback
	{
		private Callback messageCallback; //Field offset: 0x10

		public RequestCallback() { }

		public RequestCallback(Callback callback) { }

		public virtual void HandleMessage(Message msg) { }

	}

	private static Dictionary<ulong, Request> requestIDsToRequests; //Field offset: 0x0
	private static Dictionary<ulong, RequestCallback> notificationCallbacks; //Field offset: 0x8

	private static Callback() { }

	internal static void AddRequest(Request request) { }

	internal static void HandleMessage(Message msg) { }

	internal static void OnApplicationQuit() { }

	public static void RunCallbacks() { }

	internal static void SetNotificationCallback(ulong sessionId, Callback callback) { }

	internal static void SetNotificationCallback(ulong sessionId, Callback<T> callback) { }

}

