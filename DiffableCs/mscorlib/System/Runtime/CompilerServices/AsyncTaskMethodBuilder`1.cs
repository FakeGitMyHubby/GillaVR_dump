namespace System.Runtime.CompilerServices;

public struct AsyncTaskMethodBuilder`1
{
	internal static readonly Task<TAwaiter> s_defaultResultTask; //Field offset: 0x0
	private AsyncMethodBuilderCore m_coreState; //Field offset: 0x0
	private Task<TAwaiter> m_task; //Field offset: 0x0

	public Task<TAwaiter> Task
	{
		 get { } //Length: 136
	}

	private static AsyncTaskMethodBuilder`1() { }

	public void AwaitOnCompleted(ref TStateMachine awaiter, ref TStateMachine stateMachine) { }

	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public static AsyncTaskMethodBuilder<TAwaiter> Create() { }

	public Task<TAwaiter> get_Task() { }

	internal static Task<TAwaiter> GetTaskForResult(TAwaiter result) { }

	public void SetException(Exception exception) { }

	public void SetResult(TAwaiter result) { }

	internal void SetResult(Task<TAwaiter> completedTask) { }

	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	public void Start(ref TAwaiter stateMachine) { }

}

