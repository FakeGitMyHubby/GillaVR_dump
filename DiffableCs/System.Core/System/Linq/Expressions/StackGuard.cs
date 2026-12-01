namespace System.Linq.Expressions;

internal sealed class StackGuard
{
	private sealed class <GetEnumerator>d__18 : List<PersistentCall>, T, List<PieceKey>
	{
		private int <>1__state; //Field offset: 0x10
		private Expression <>2__current; //Field offset: 0x18
		public BlockExpressionList <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__18(int <>1__state) { }

		private bool MoveNext() { }

		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private int _executionStackCount; //Field offset: 0x10

	public StackGuard() { }

	public void RunOnEmptyStack(Action<TDelegate, T> action, TDelegate arg1, T arg2) { }

	private T1 RunOnEmptyStackCore(Func<object, T1> action, object state) { }

	public bool TryEnterOnCurrentStack() { }

}

