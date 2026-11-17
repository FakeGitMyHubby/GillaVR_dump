namespace System.Net;

internal class WebCompletionSource`1
{
	[CompilerGenerated]
	private struct <WaitAsync>d__46 : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public int millisecondTimeout; //Field offset: 0x20
		public Task workerTask; //Field offset: 0x28
		private CancellationTokenSource <cts>5__2; //Field offset: 0x30
		private Task <timeoutTask>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal class Result
	{
		[CompilerGenerated]
		private readonly Status<T> <Status>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly T <Argument>k__BackingField; //Field offset: 0x0

		public T Argument
		{
			[CompilerGenerated]
			 get { } //Length: 12
		}

		public ExceptionDispatchInfo Error
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public Status<T> Status
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public bool Success
		{
			 get { } //Length: 16
		}

		public Result(T argument) { }

		public Result(Status<T> state, ExceptionDispatchInfo error) { }

		[CompilerGenerated]
		public T get_Argument() { }

		[CompilerGenerated]
		public ExceptionDispatchInfo get_Error() { }

		[CompilerGenerated]
		public Status<T> get_Status() { }

		public bool get_Success() { }

	}

	internal enum Status : int
	{
		Running = null,
		Completed = null,
		Canceled = null,
		Faulted = null,
	}

	private TaskCompletionSource<Result<T>> completion; //Field offset: 0x0
	private Result<T> currentResult; //Field offset: 0x0

	internal Result<T> CurrentResult
	{
		 get { } //Length: 8
	}

	internal Status<T> CurrentStatus
	{
		 get { } //Length: 24
	}

	internal Task Task
	{
		 get { } //Length: 24
	}

	public WebCompletionSource`1(bool runAsync = null) { }

	internal Result<T> get_CurrentResult() { }

	internal Status<T> get_CurrentStatus() { }

	internal Task get_Task() { }

	public void ThrowOnError() { }

	public bool TrySetCanceled() { }

	public bool TrySetCanceled(OperationCanceledException error) { }

	public bool TrySetCompleted(T argument) { }

	public bool TrySetCompleted() { }

	public bool TrySetException(Exception error) { }

	[AsyncStateMachine(typeof(<WaitForCompletion>d__15))]
	public Task<T> WaitForCompletion() { }

}

