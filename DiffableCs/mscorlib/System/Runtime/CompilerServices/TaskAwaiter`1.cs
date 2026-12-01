namespace System.Runtime.CompilerServices;

public struct TaskAwaiter`1 : T, IElementReaderWriter<T>
{
	private readonly Task<TResult> m_task; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 24
	}

	internal TaskAwaiter`1(Task<TResult> task) { }

	public bool get_IsCompleted() { }

	public TResult GetResult() { }

	public void OnCompleted(Action continuation) { }

	public void UnsafeOnCompleted(Action continuation) { }

}

