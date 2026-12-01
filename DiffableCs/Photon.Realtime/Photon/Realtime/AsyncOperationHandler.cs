namespace Photon.Realtime;

public class AsyncOperationHandler : PlayFabRequestEvent<ConsumeXboxEntitlementsRequest>
{
	private TaskCompletionSource<short> _result; //Field offset: 0x10
	private CancellationTokenSource _cancellation; //Field offset: 0x18
	private ConcurrentQueue<IDisposable> <Disposables>k__BackingField; //Field offset: 0x20
	private string <Name>k__BackingField; //Field offset: 0x28

	public TaskCompletionSource<short> CompletionSource
	{
		 get { } //Length: 8
	}

	public ConcurrentQueue<IDisposable> Disposables
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsCancellationRequested
	{
		 get { } //Length: 20
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Task<short> Task
	{
		 get { } //Length: 72
	}

	public CancellationToken Token
	{
		 get { } //Length: 108
	}

	public AsyncOperationHandler(float operationTimeoutSec) { }

	public AsyncOperationHandler() { }

	private void <.ctor>b__18_0() { }

	public void Dispose() { }

	public TaskCompletionSource<short> get_CompletionSource() { }

	public ConcurrentQueue<IDisposable> get_Disposables() { }

	public bool get_IsCancellationRequested() { }

	public string get_Name() { }

	public Task<short> get_Task() { }

	public CancellationToken get_Token() { }

	private void set_Disposables(ConcurrentQueue<IDisposable> value) { }

	public void set_Name(string value) { }

	public void SetException(Exception e) { }

	public void SetResult(short result) { }

}

