namespace Fusion;

[IsReadOnly]
public struct NetworkSceneAsyncOp : Action<UpdatePlayerCustomPropertiesResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Action<NetworkSceneAsyncOp> action; //Field offset: 0x10
		public NetworkSceneAsyncOp captured; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <AddOnCompleted>b__0(AsyncOperation _) { }

		internal void <AddOnCompleted>b__1(IAsyncOperation _) { }

		internal void <AddOnCompleted>b__2(Task _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public SynchronizationContext capturedContext; //Field offset: 0x10
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal void <OnCompleted>b__0(NetworkSceneAsyncOp _) { }

	}

	public struct Awaiter : Action<UpdateInventoryItemsResponse>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Predicate<NetworkRunner> <>9__11_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal bool <InvokeRender>b__11_0(NetworkRunner x) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public Action continuation; //Field offset: 0x10
			public SendOrPostCallback <>9__1; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <OnCompleted>b__1(object __) { }

		}

		private NetworkSceneAsyncOp _op; //Field offset: 0x0

		public bool IsCompleted
		{
			[IsReadOnly]
			 get { } //Length: 4
		}

		public Awaiter(in NetworkSceneAsyncOp op) { }

		[IsReadOnly]
		public bool get_IsCompleted() { }

		public void GetResult() { }

		public void OnCompleted(Action continuation) { }

	}

	public readonly SceneRef SceneRef; //Field offset: 0x0
	private readonly object _data; //Field offset: 0x8

	public Exception Error
	{
		 get { } //Length: 344
	}

	public bool IsDone
	{
		 get { } //Length: 436
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 8
	}

	private NetworkSceneAsyncOp(SceneRef sceneRef, object data) { }

	private NetworkSceneAsyncOp(SceneRef sceneRef) { }

	public void AddOnCompleted(Action<NetworkSceneAsyncOp> action) { }

	[AsyncStateMachine(typeof(<CreateDeferredOpTask>d__17))]
	[DebuggerStepThrough]
	private static Task CreateDeferredOpTask(SceneRef sceneRef, Task blockingTask, NetworkRunner runner, Func<NetworkRunner, SceneRef, NetworkSceneAsyncOp> op) { }

	public static NetworkSceneAsyncOp FromAsyncOperation(SceneRef sceneRef, AsyncOperation asyncOp) { }

	public static NetworkSceneAsyncOp FromCompleted(SceneRef sceneRef) { }

	public static NetworkSceneAsyncOp FromCoroutine(SceneRef sceneRef, ICoroutine coroutine) { }

	internal static NetworkSceneAsyncOp FromDeferred(SceneRef sceneRef, Task blockingTask, NetworkRunner runner, Func<NetworkRunner, SceneRef, NetworkSceneAsyncOp> op) { }

	public static NetworkSceneAsyncOp FromError(SceneRef sceneRef, Exception error) { }

	public static NetworkSceneAsyncOp FromTask(SceneRef sceneRef, Task task) { }

	public Exception get_Error() { }

	public bool get_IsDone() { }

	public bool get_IsValid() { }

	public Awaiter GetAwaiter() { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

	internal void ThrowIfError() { }

}

