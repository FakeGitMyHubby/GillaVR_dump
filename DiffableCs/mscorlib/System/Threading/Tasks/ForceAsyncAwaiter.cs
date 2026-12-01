namespace System.Threading.Tasks;

internal struct ForceAsyncAwaiter : IConstructor<BackgroundPosition>, T
{
	private readonly Task _task; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 8
	}

	internal ForceAsyncAwaiter(Task task) { }

	public bool get_IsCompleted() { }

	public ForceAsyncAwaiter GetAwaiter() { }

	public void GetResult() { }

	public void OnCompleted(Action action) { }

	public void UnsafeOnCompleted(Action action) { }

}

