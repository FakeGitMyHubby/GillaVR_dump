namespace System.Runtime.CompilerServices;

internal struct AsyncMethodBuilderCore
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Task innerTask; //Field offset: 0x10
		public Action continuation; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <OutputAsyncCausalityEvents>b__0() { }

	}

	[IsReadOnly]
	public struct ConfiguredTaskAwaiter : T, T
	{
		private readonly Task<TResult> m_task; //Field offset: 0x0
		private readonly bool m_continueOnCapturedContext; //Field offset: 0x0

		public bool IsCompleted
		{
			 get { } //Length: 24
		}

		internal ConfiguredTaskAwaiter(Task<TResult> task, bool continueOnCapturedContext) { }

		public bool get_IsCompleted() { }

		[StackTraceHidden]
		public TResult GetResult() { }

		public void OnCompleted(Action continuation) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}

	private class ContinuationWrapper
	{
		internal readonly Action m_continuation; //Field offset: 0x10
		private readonly Action m_invokeAction; //Field offset: 0x18
		internal readonly Task m_innerTask; //Field offset: 0x20

		internal ContinuationWrapper(Action continuation, Action invokeAction, Task innerTask) { }

		internal void Invoke() { }

	}

	internal sealed class MoveNextRunner
	{
		private static ContextCallback s_invokeMoveNext; //Field offset: 0x0
		private readonly ExecutionContext m_context; //Field offset: 0x10
		internal IAsyncStateMachine m_stateMachine; //Field offset: 0x18

		internal MoveNextRunner(ExecutionContext context, IAsyncStateMachine stateMachine) { }

		private static void InvokeMoveNext(object stateMachine) { }

		internal void Run() { }

	}

	internal IAsyncStateMachine m_stateMachine; //Field offset: 0x0
	internal Action m_defaultContextAction; //Field offset: 0x8

	internal static Action CreateContinuationWrapper(Action continuation, Action invokeAction, Task innerTask = null) { }

	internal Action GetCompletionAction(Task taskForTracing, ref MoveNextRunner runnerToInitialize) { }

	private Action OutputAsyncCausalityEvents(Task innerTask, Action continuation) { }

	internal void PostBoxInitialization(IAsyncStateMachine stateMachine, MoveNextRunner runner, Task builtTask) { }

	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext) { }

	internal static Task TryGetContinuationTask(Action action) { }

}

