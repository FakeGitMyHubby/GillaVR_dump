namespace System.Runtime.CompilerServices;

public struct AsyncValueTaskMethodBuilder`1
{
	private AsyncTaskMethodBuilder<TAwaiter> _methodBuilder; //Field offset: 0x0
	private TAwaiter _result; //Field offset: 0x0
	private bool _haveResult; //Field offset: 0x0
	private bool _useBuilder; //Field offset: 0x0

	public ValueTask<TAwaiter> Task
	{
		 get { } //Length: 252
	}

	public void AwaitUnsafeOnCompleted(ref TDelegate awaiter, ref TStateMachine stateMachine) { }

	public static AsyncValueTaskMethodBuilder<TAwaiter> Create() { }

	public ValueTask<TAwaiter> get_Task() { }

	public void SetException(Exception exception) { }

	public void SetResult(TAwaiter result) { }

	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	public void Start(ref TDelegate stateMachine) { }

}

