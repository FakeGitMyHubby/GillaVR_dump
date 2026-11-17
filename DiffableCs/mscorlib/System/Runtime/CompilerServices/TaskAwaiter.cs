namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct TaskAwaiter : T, TKey
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__9_0(object state) { }

	}

	internal readonly Task m_task; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 24
	}

	internal TaskAwaiter(Task task) { }

	public bool get_IsCompleted() { }

	[StackTraceHidden]
	public void GetResult() { }

	[StackTraceHidden]
	private static void HandleNonSuccessAndDebuggerNotification(Task task) { }

	public void OnCompleted(Action continuation) { }

	internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) { }

	private static Action OutputWaitEtwEvents(Task task, Action continuation) { }

	[StackTraceHidden]
	private static void ThrowForNonSuccess(Task task) { }

	public void UnsafeOnCompleted(Action continuation) { }

	[StackTraceHidden]
	internal static void ValidateEnd(Task task) { }

}

