namespace System.Threading.Tasks;

public class TaskCompletionSource`1
{
	private readonly Task<T> _task; //Field offset: 0x0

	public Task<T> Task
	{
		 get { } //Length: 8
	}

	public TaskCompletionSource`1() { }

	public TaskCompletionSource`1(TaskCreationOptions creationOptions) { }

	public TaskCompletionSource`1(object state) { }

	public TaskCompletionSource`1(object state, TaskCreationOptions creationOptions) { }

	public Task<T> get_Task() { }

	public void SetException(Exception exception) { }

	public void SetResult(T result) { }

	private void SpinUntilCompleted() { }

	public bool TrySetCanceled() { }

	public bool TrySetCanceled(CancellationToken cancellationToken) { }

	public bool TrySetException(Exception exception) { }

	public bool TrySetResult(T result) { }

}

