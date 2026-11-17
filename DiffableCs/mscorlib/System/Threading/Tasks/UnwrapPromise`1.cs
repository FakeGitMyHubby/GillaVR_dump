namespace System.Threading.Tasks;

internal sealed class UnwrapPromise`1 : TKeyType
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<object> <>9__247_0; //Field offset: 0x8
		public static TimerCallback <>9__247_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ContingentProperties <.cctor>b__271_0() { }

		internal bool <.cctor>b__271_1(Task t) { }

		internal bool <.cctor>b__271_2(object tc) { }

		internal void <Delay>b__247_0(object state) { }

		internal void <Delay>b__247_1(object state) { }

	}

	private byte _state; //Field offset: 0x0
	private readonly bool _lookForOce; //Field offset: 0x0

	public bool InvokeMayRunArbitraryCode
	{
		 get { } //Length: 8
	}

	public UnwrapPromise`1(Task outerTask, bool lookForOce) { }

	public bool get_InvokeMayRunArbitraryCode() { }

	public void Invoke(Task completingTask) { }

	private void InvokeCore(Task completingTask) { }

	private void InvokeCoreAsync(Task completingTask) { }

	private void ProcessCompletedOuterTask(Task task) { }

	private void ProcessInnerTask(Task task) { }

	private bool TrySetFromTask(Task task, bool lookForOce) { }

}

