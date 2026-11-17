namespace Fusion.Async;

public static class TaskManager
{
	private sealed class <<Run>b__0>d : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public <>c__DisplayClass9_0 <>4__this; //Field offset: 0x30
		private Exception <e>5__1; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		public <<Run>b__0>d() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[IsReadOnly]
		public struct ConversionResult
		{
			public readonly int CharacterCount; //Field offset: 0x0
			public readonly int CodePointCount; //Field offset: 0x4

			public ConversionResult(int words, int characters) { }

		}

		public CancellationToken cancellationToken; //Field offset: 0x10
		public Func<CancellationToken, Task> action; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		[AsyncStateMachine(typeof(<<ContinueWhenAll>b__0>d))]
		[DebuggerStepThrough]
		internal Task <ContinueWhenAll>b__0(Task[] tasks) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action recurringAction; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal Task<bool> <Service>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		private sealed class <<ContinueWhenAll>b__0>d : T
		{
			public int <>1__state; //Field offset: 0x10
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
			public Task[] tasks; //Field offset: 0x30
			public <>c__DisplayClass10_0 <>4__this; //Field offset: 0x38
			private Exception <e>5__1; //Field offset: 0x40
			private TaskAwaiter <>u__1; //Field offset: 0x48

			public <<ContinueWhenAll>b__0>d() { }

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public string serviceName; //Field offset: 0x10
		public Func<Task<bool>> recurringAction; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public int interval; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		[AsyncStateMachine(typeof(<<Service>b__0>d))]
		[DebuggerStepThrough]
		internal Task <Service>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		private sealed class <<Service>b__0>d : IEnumerator<TValue>
		{
			public int <>1__state; //Field offset: 0x10
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
			public <>c__DisplayClass8_0 <>4__this; //Field offset: 0x30
			private bool <>s__1; //Field offset: 0x38
			private Exception <e>5__2; //Field offset: 0x40
			private TaskAwaiter <>u__1; //Field offset: 0x48
			private TaskAwaiter<bool> <>u__2; //Field offset: 0x50

			public <<Service>b__0>d() { }

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public CancellationToken cancellationToken; //Field offset: 0x10
		public Func<CancellationToken, Task> action; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		[AsyncStateMachine(typeof(<<Run>b__0>d))]
		[DebuggerStepThrough]
		internal Task <Run>b__0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private static TaskFactory <TaskFactory>k__BackingField; //Field offset: 0x0
	public static readonly Task<bool> True; //Field offset: 0x8
	public static readonly Task<bool> False; //Field offset: 0x10

	private static TaskFactory TaskFactory
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 104
	}

	private static TaskManager() { }

	public static Task ContinueWhenAll(Task[] precedingTasks, Func<CancellationToken, Task> action, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Delay>d__11))]
	[DebuggerStepThrough]
	public static Task Delay(int delay, CancellationToken token = null) { }

	[CompilerGenerated]
	private static TaskFactory get_TaskFactory() { }

	public static Task Run(Func<CancellationToken, Task> action, CancellationToken cancellationToken, TaskCreationOptions options = null) { }

	public static Task Service(Action recurringAction, CancellationToken cancellationToken, int interval, string serviceName = null) { }

	public static Task Service(Func<Task<bool>> recurringAction, CancellationToken cancellationToken, int interval, string serviceName = null) { }

	[CompilerGenerated]
	private static void set_TaskFactory(TaskFactory value) { }

	[Conditional("FUSION_UNITY")]
	public static void Setup() { }

}

