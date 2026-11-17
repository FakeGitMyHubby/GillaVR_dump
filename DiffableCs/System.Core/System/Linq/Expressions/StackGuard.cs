namespace System.Linq.Expressions;

internal sealed class StackGuard
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__18 : T, ICollection<TElement>, T
	{
		private int <>1__state; //Field offset: 0x10
		private Expression <>2__current; //Field offset: 0x18
		public BlockExpressionList <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__18(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private int _executionStackCount; //Field offset: 0x10

	public StackGuard() { }

	public void RunOnEmptyStack(Action<T1, T2> action, T1 arg1, T2 arg2) { }

	private R RunOnEmptyStackCore(Func<object, R> action, object state) { }

	public bool TryEnterOnCurrentStack() { }

}

