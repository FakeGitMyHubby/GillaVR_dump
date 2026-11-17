namespace Photon.Realtime;

public class AsyncOperationHandler : T
{
	private TaskCompletionSource<short> _result; //Field offset: 0x10
	private CancellationTokenSource _cancellation; //Field offset: 0x18
	[CompilerGenerated]
	private ConcurrentQueue<IDisposable> <Disposables>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x28

	public TaskCompletionSource<short> CompletionSource
	{
		 get { } //Length: 8
	}

	public ConcurrentQueue<IDisposable> Disposables
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsCancellationRequested
	{
		 get { } //Length: 20
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	public void Dispose() { }

	public TaskCompletionSource<short> get_CompletionSource() { }

	[CompilerGenerated]
	public ConcurrentQueue<IDisposable> get_Disposables() { }

	public bool get_IsCancellationRequested() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Task<short> get_Task() { }

	public CancellationToken get_Token() { }

	[CompilerGenerated]
	private void set_Disposables(ConcurrentQueue<IDisposable> value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	public void SetException(Exception e) { }

	public void SetResult(short result) { }

}

