namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ConfiguredValueTaskAwaitable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>> <>9__201_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Dictionary<ValueTuple<Type, string>, ICustomMarshaler> <GetCustomMarshalerInstance>b__201_0() { }

	}

	private readonly ValueTask _value; //Field offset: 0x0

	internal ConfiguredValueTaskAwaitable(ValueTask value) { }

	public ConfiguredValueTaskAwaiter GetAwaiter() { }

}

