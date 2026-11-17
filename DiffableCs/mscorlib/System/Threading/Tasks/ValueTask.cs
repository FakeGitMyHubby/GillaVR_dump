namespace System.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder))]
[IsReadOnly]
public struct ValueTask : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__4_0(object state) { }

	}

	private static readonly Task s_canceledTask; //Field offset: 0x0
	internal readonly object _obj; //Field offset: 0x0
	internal readonly short _token; //Field offset: 0x8
	internal readonly bool _continueOnCapturedContext; //Field offset: 0xA

	internal static Task CompletedTask
	{
		 get { } //Length: 136
	}

	public bool IsCompleted
	{
		 get { } //Length: 260
	}

	public bool IsCompletedSuccessfully
	{
		 get { } //Length: 272
	}

	private static ValueTask() { }

	public ValueTask(Task task) { }

	public ValueTask(IValueTaskSource source, short token) { }

	private ValueTask(object obj, short token, bool continueOnCapturedContext) { }

	public Task AsTask() { }

	public ConfiguredValueTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) { }

	public override bool Equals(object obj) { }

	public bool Equals(ValueTask other) { }

	internal static Task get_CompletedTask() { }

	public bool get_IsCompleted() { }

	public bool get_IsCompletedSuccessfully() { }

	public ValueTaskAwaiter GetAwaiter() { }

	public override int GetHashCode() { }

	private Task GetTaskForValueTaskSource(IValueTaskSource t) { }

	[StackTraceHidden]
	internal void ThrowIfCompletedUnsuccessfully() { }

}

