namespace System.Threading;

internal class CancellationCallbackInfo
{
	private sealed class LinkedNCancellationTokenSource : CancellationTokenSource
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal void <.cctor>b__26_0(object obj) { }

		}

		internal static readonly Action<object> s_linkedTokenCancelDelegate; //Field offset: 0x0

		private static LinkedNCancellationTokenSource() { }

	}

	private static ContextCallback s_executionContextCallback; //Field offset: 0x0
	internal readonly Action<object> Callback; //Field offset: 0x10
	internal readonly object StateForCallback; //Field offset: 0x18
	internal readonly ExecutionContext TargetExecutionContext; //Field offset: 0x20
	internal readonly CancellationTokenSource CancellationTokenSource; //Field offset: 0x28

	internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource) { }

	internal void ExecuteCallback() { }

	private static void ExecutionContextCallback(object obj) { }

}

