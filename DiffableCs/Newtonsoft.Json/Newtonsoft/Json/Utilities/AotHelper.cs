namespace Newtonsoft.Json.Utilities;

public static class AotHelper
{
	private sealed class <>c__1`1
	{
		public static readonly <>c__1<TKey> <>9; //Field offset: 0x0
		public static Action <>9__1_0; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		internal void <EnsureType>b__1_0() { }

	}

	private sealed class <>c__2`1
	{
		public static readonly <>c__2<TValue> <>9; //Field offset: 0x0
		public static Action <>9__2_0; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		internal void <EnsureList>b__2_0() { }

	}

	private struct <WriteTokenSyncReadingAsync>d__31 : KeyValuePair<ulong, ValueTuple<__Canon, int>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonWriter <>4__this; //Field offset: 0x20
		public JsonReader reader; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private int <initialDepth>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static bool s_alwaysFalse; //Field offset: 0x0

	private static AotHelper() { }

	public static void Ensure(Action action) { }

	public static void EnsureDictionary() { }

	public static void EnsureList() { }

	public static void EnsureType() { }

	public static bool IsFalse() { }

}

