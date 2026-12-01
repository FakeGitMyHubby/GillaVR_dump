namespace System.Threading.Tasks;

public class TaskFactory`1
{
	private sealed class <>c
	{
		public static readonly <>c<TResult> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__20_0() { }

	}

	private sealed class <>c__DisplayClass35_0
	{
		public Func<IAsyncResult, TResult> endFunction; //Field offset: 0x0
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		public Task<TResult> promise; //Field offset: 0x0

		public <>c__DisplayClass35_0() { }

		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	private sealed class <>c__DisplayClass38_0`1
	{
		public Func<IAsyncResult, TInstance> endFunction; //Field offset: 0x0
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		public Task<TInstance> promise; //Field offset: 0x0

		public <>c__DisplayClass38_0`1() { }

		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	private sealed class <>c__DisplayClass41_0`2
	{
		public Func<IAsyncResult, TResult> endFunction; //Field offset: 0x0
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		public Task<TResult> promise; //Field offset: 0x0

		public <>c__DisplayClass41_0`2() { }

		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	private sealed class FromAsyncTrimPromise`1
	{
		internal static readonly AsyncCallback s_completeFromAsyncResult; //Field offset: 0x0
		private TArgs m_thisRef; //Field offset: 0x0
		private Func<TArgs, IAsyncResult, TInstance> m_endMethod; //Field offset: 0x0

		private static FromAsyncTrimPromise`1() { }

		internal FromAsyncTrimPromise`1(TArgs thisRef, Func<TArgs, IAsyncResult, TInstance> endMethod) { }

		internal void Complete(TArgs thisRef, Func<TArgs, IAsyncResult, TInstance> endMethod, IAsyncResult asyncResult, bool requiresSynchronization) { }

		internal static void CompleteFromAsyncResult(IAsyncResult asyncResult) { }

	}

	private CancellationToken m_defaultCancellationToken; //Field offset: 0x0
	private TaskScheduler m_defaultScheduler; //Field offset: 0x0
	private TaskCreationOptions m_defaultCreationOptions; //Field offset: 0x0
	private TaskContinuationOptions m_defaultContinuationOptions; //Field offset: 0x0

	public TaskFactory`1() { }

	public TaskFactory`1(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	internal static Task<TArg2> ContinueWhenAllImpl(Task[] tasks, Func<Task[], TArg2> continuationFunction, TaskContinuationOptions continuationOptions, CancellationToken cancellationToken, TaskScheduler scheduler) { }

	private static Task<TArg2> CreateCanceledTask(TaskContinuationOptions continuationOptions, CancellationToken ct) { }

	public Task<TArg2> FromAsync(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TArg2> endMethod, object state) { }

	public Task<TArg2> FromAsync(Func<TResult, AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TArg2> endMethod, TResult arg1, object state) { }

	private static void FromAsyncCoreLogic(IAsyncResult iar, Func<IAsyncResult, TArg2> endFunction, Action<IAsyncResult> endAction, Task<TArg2> promise, bool requiresSynchronization) { }

	internal static Task<TArg2> FromAsyncImpl(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TArg2> endFunction, Action<IAsyncResult> endAction, object state, TaskCreationOptions creationOptions) { }

	internal static Task<TArg2> FromAsyncImpl(Func<TResult, AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TArg2> endFunction, Action<IAsyncResult> endAction, TResult arg1, object state, TaskCreationOptions creationOptions) { }

	internal static Task<TArg2> FromAsyncImpl(Func<TArg1, TArg1, AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TArg2> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, TArg1 arg2, object state, TaskCreationOptions creationOptions) { }

	internal static Task<TArg2> FromAsyncTrim(TArg1 thisRef, TArg2 args, Func<TArg1, TArg2, AsyncCallback, object, IAsyncResult> beginMethod, Func<TArg1, IAsyncResult, TArg2> endMethod) { }

	public Task<TArg2> StartNew(Func<object, TArg2> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

}

