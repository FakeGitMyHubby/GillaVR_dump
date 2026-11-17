namespace System.Runtime.CompilerServices;

[IsReadOnly]
public struct ConfiguredTaskAwaitable`1
{
	[IsReadOnly]
	public struct ConfiguredTaskAwaiter : T, T
	{
		internal readonly Task m_task; //Field offset: 0x0
		internal readonly bool m_continueOnCapturedContext; //Field offset: 0x8

		public bool IsCompleted
		{
			 get { } //Length: 24
		}

		internal ConfiguredTaskAwaiter(Task task, bool continueOnCapturedContext) { }

		public bool get_IsCompleted() { }

		[StackTraceHidden]
		public void GetResult() { }

		public void OnCompleted(Action continuation) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly ConfiguredTaskAwaiter<TResult> m_configuredTaskAwaiter; //Field offset: 0x0

	internal ConfiguredTaskAwaitable`1(Task<TResult> task, bool continueOnCapturedContext) { }

	public ConfiguredTaskAwaiter<TResult> GetAwaiter() { }

}

