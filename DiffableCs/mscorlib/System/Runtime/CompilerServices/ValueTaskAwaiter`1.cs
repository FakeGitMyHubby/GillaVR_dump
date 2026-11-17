namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ValueTaskAwaiter`1 : T, T
{
	private readonly ValueTask<TResult> _value; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 56
	}

	internal ValueTaskAwaiter`1(ValueTask<TResult> value) { }

	public bool get_IsCompleted() { }

	[StackTraceHidden]
	public TResult GetResult() { }

	public void OnCompleted(Action continuation) { }

	public void UnsafeOnCompleted(Action continuation) { }

}

