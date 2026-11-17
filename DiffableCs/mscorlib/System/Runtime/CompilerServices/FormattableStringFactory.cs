namespace System.Runtime.CompilerServices;

public static class FormattableStringFactory
{
	[IsReadOnly]
	public struct ConfiguredValueTaskAwaiter : T, T
	{
		private readonly ValueTask<TResult> _value; //Field offset: 0x0

		public bool IsCompleted
		{
			 get { } //Length: 56
		}

		internal ConfiguredValueTaskAwaiter(ValueTask<TResult> value) { }

		public bool get_IsCompleted() { }

		[StackTraceHidden]
		public TResult GetResult() { }

		public void OnCompleted(Action continuation) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}


	public static FormattableString Create(string format, object[] arguments) { }

}

