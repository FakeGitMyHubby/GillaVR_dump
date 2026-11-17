namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct TaskAwaiter`1 : T, T
{
	private readonly Task<TResult> m_task; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 24
	}

	internal TaskAwaiter`1(Task<TResult> task) { }

	public bool get_IsCompleted() { }

	[StackTraceHidden]
	public TResult GetResult() { }

	public void OnCompleted(Action continuation) { }

	public void UnsafeOnCompleted(Action continuation) { }

}

