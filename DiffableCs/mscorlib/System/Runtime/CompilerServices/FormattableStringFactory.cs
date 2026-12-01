namespace System.Runtime.CompilerServices;

public static class FormattableStringFactory
{
	public struct ConfiguredValueTaskAwaiter : IElementReaderWriter<T>, T
	{
		private readonly ValueTask<TStateMachine> _value; //Field offset: 0x0

		public bool IsCompleted
		{
			 get { } //Length: 56
		}

		internal ConfiguredValueTaskAwaiter(ValueTask<TStateMachine> value) { }

		public bool get_IsCompleted() { }

		public TStateMachine GetResult() { }

		public void OnCompleted(Action continuation) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}


	public static FormattableString Create(string format, object[] arguments) { }

}

