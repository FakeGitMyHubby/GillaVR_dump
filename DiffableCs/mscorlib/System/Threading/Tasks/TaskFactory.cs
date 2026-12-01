namespace System.Threading.Tasks;

public class TaskFactory
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<object> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Run>b__2_0(object state) { }

	}

	private sealed class CompleteOnCountdownPromise : IConstructor<Cursor>
	{
		private readonly Task[] _tasks; //Field offset: 0x58
		private int _count; //Field offset: 0x60

		public bool InvokeMayRunArbitraryCode
		{
			 get { } //Length: 8
		}

		internal override bool ShouldNotifyDebuggerOfWaitCompletion
		{
			 get { } //Length: 116
		}

		internal CompleteOnCountdownPromise(Task[] tasksCopy) { }

		public bool get_InvokeMayRunArbitraryCode() { }

		internal override bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

		public void Invoke(Task completingTask) { }

	}

	private readonly CancellationToken m_defaultCancellationToken; //Field offset: 0x10
	private readonly TaskScheduler m_defaultScheduler; //Field offset: 0x18
	private readonly TaskCreationOptions m_defaultCreationOptions; //Field offset: 0x20
	private readonly TaskContinuationOptions m_defaultContinuationOptions; //Field offset: 0x24

	public TaskContinuationOptions ContinuationOptions
	{
		 get { } //Length: 8
	}

	public TaskCreationOptions CreationOptions
	{
		 get { } //Length: 8
	}

	public TaskScheduler Scheduler
	{
		 get { } //Length: 8
	}

	public TaskFactory() { }

	public TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	internal static void CheckCreationOptions(TaskCreationOptions creationOptions) { }

	internal static void CheckFromAsyncOptions(TaskCreationOptions creationOptions, bool hasBeginMethod) { }

	internal static Task[] CheckMultiContinuationTasksAndCopy(Task[] tasks) { }

	internal static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions) { }

	internal static Task<Task[]> CommonCWAllLogic(Task[] tasksCopy) { }

	internal static Task<Task> CommonCWAnyLogic(IList<Task> tasks) { }

	public Task<TArg1> ContinueWhenAll(Task[] tasks, Func<Task[], TArg1> continuationFunction, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	public Task FromAsync(Func<TArg1, TArg2, AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, object state, TaskCreationOptions creationOptions) { }

	public Task FromAsync(Func<TArg1, TArg1, AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg1 arg2, object state) { }

	public Task FromAsync(Func<TResult, AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TResult arg1, object state, TaskCreationOptions creationOptions) { }

	public Task FromAsync(Func<TResult, AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TResult arg1, object state) { }

	public TaskContinuationOptions get_ContinuationOptions() { }

	public TaskCreationOptions get_CreationOptions() { }

	public TaskScheduler get_Scheduler() { }

	private TaskScheduler GetDefaultScheduler(Task currTask) { }

	public Task<TResult> StartNew(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	public Task<TResult> StartNew(Func<TResult> function, CancellationToken cancellationToken) { }

	public Task<TAntecedentResult> StartNew(Func<TAntecedentResult> function) { }

	public Task StartNew(Action<object> action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	public Task StartNew(Action action, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	public Task StartNew(Action action) { }

	public Task<TResult> StartNew(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	public Task<TResult> StartNew(Func<TResult> function, TaskCreationOptions creationOptions) { }

}

