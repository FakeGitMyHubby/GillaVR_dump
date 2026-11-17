namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ValueTaskAwaiter : T, TValueType
{
	private sealed class ConcreteFormattableString : FormattableString
	{
		private readonly string _format; //Field offset: 0x10
		private readonly object[] _arguments; //Field offset: 0x18

		public override int ArgumentCount
		{
			 get { } //Length: 24
		}

		public override string Format
		{
			 get { } //Length: 8
		}

		internal ConcreteFormattableString(string format, object[] arguments) { }

		public override int get_ArgumentCount() { }

		public override string get_Format() { }

		public override object GetArgument(int index) { }

		public override object[] GetArguments() { }

		public override string ToString(IFormatProvider formatProvider) { }

	}

	internal static readonly Action<object> s_invokeActionDelegate; //Field offset: 0x0
	private readonly ValueTask _value; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 320
	}

	private static ValueTaskAwaiter() { }

	internal ValueTaskAwaiter(ValueTask value) { }

	public bool get_IsCompleted() { }

	[StackTraceHidden]
	public void GetResult() { }

	public void OnCompleted(Action continuation) { }

	public void UnsafeOnCompleted(Action continuation) { }

}

