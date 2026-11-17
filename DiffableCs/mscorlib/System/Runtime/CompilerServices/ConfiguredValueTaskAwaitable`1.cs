namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ConfiguredValueTaskAwaitable`1
{
	[IsReadOnly]
	public struct ConfiguredValueTaskAwaiter : T, T
	{
		private readonly ValueTask _value; //Field offset: 0x0

		public bool IsCompleted
		{
			 get { } //Length: 320
		}

		internal ConfiguredValueTaskAwaiter(ValueTask value) { }

		public bool get_IsCompleted() { }

		[StackTraceHidden]
		public void GetResult() { }

		public void OnCompleted(Action continuation) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly ValueTask<TResult> _value; //Field offset: 0x0

	internal ConfiguredValueTaskAwaitable`1(ValueTask<TResult> value) { }

	public ConfiguredValueTaskAwaiter<TResult> GetAwaiter() { }

}

