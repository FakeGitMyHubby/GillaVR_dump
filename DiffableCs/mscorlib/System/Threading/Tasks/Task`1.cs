namespace System.Threading.Tasks;

public class Task`1 : Task
{
	private static TaskFactory<TNewResult> s_defaultFactory; //Field offset: 0x0
	internal TNewResult m_result; //Field offset: 0x0

	public static TaskFactory<TNewResult> Factory
	{
		 get { } //Length: 252
	}

	public TNewResult Result
	{
		 get { } //Length: 84
	}

	internal TNewResult ResultOnSuccess
	{
		 get { } //Length: 8
	}

	internal Task`1() { }

	internal Task`1(object state, TaskCreationOptions options) { }

	internal Task`1(TNewResult result) { }

	internal Task`1(bool canceled, TNewResult result, TaskCreationOptions creationOptions, CancellationToken ct) { }

	public Task`1(Func<TNewResult> function, CancellationToken cancellationToken) { }

	public Task`1(Func<object, TNewResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) { }

	internal Task`1(Func<TNewResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	internal Task`1(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	public ConfiguredTaskAwaitable<TNewResult> ConfigureAwait(bool continueOnCapturedContext) { }

	public Task<TResult> ContinueWith(Func<Task<TNewResult>, TResult> continuationFunction, TaskContinuationOptions continuationOptions) { }

	public Task<TResult> ContinueWith(Func<Task<TNewResult>, TResult> continuationFunction, TaskScheduler scheduler) { }

	internal Task ContinueWith(Action<Task<TNewResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	public Task ContinueWith(Action<Task<TNewResult>> continuationAction, TaskScheduler scheduler) { }

	public Task ContinueWith(Action<Task<TNewResult>> continuationAction) { }

	internal Task<TNewResult> ContinueWith(Func<Task<TNewResult>, object, TNewResult> continuationFunction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	internal Task<TNewResult> ContinueWith(Func<Task<TNewResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	internal void DangerousSetResult(TNewResult result) { }

	public static TaskFactory<TNewResult> get_Factory() { }

	public TNewResult get_Result() { }

	internal TNewResult get_ResultOnSuccess() { }

	public TaskAwaiter<TNewResult> GetAwaiter() { }

	internal TNewResult GetResultCore(bool waitCompletionNotification) { }

	internal override void InnerInvoke() { }

	internal static Task<TNewResult> StartNew(Task parent, Func<object, TNewResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	internal static Task<TNewResult> StartNew(Task parent, Func<TNewResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	internal bool TrySetResult(TNewResult result) { }

}

