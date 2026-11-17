namespace System.Linq.Expressions.Interpreter;

internal sealed class LabelInfo
{
	[CompilerGenerated]
	private sealed class <GetStackTraceDebugInfo>d__29 : IComparable<TValue>, T, IComparable<T>, T, IComparable<TKey>
	{
		private int <>1__state; //Field offset: 0x10
		private InterpretedFrameInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public InterpretedFrame <>4__this; //Field offset: 0x30
		private InterpretedFrame <frame>5__2; //Field offset: 0x38

		private InterpretedFrameInfo System.Collections.Generic.IEnumerator<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetStackTraceDebugInfo>d__29(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<InterpretedFrameInfo> System.Collections.Generic.IEnumerable<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private InterpretedFrameInfo System.Collections.Generic.IEnumerator<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private readonly LabelTarget _node; //Field offset: 0x10
	private BranchLabel _label; //Field offset: 0x18
	private object _definitions; //Field offset: 0x20
	private readonly List<LabelScopeInfo> _references; //Field offset: 0x28
	private bool _acrossBlockJump; //Field offset: 0x30

	private bool HasDefinitions
	{
		 get { } //Length: 16
	}

	private bool HasMultipleDefinitions
	{
		 get { } //Length: 124
	}

	internal LabelInfo(LabelTarget node) { }

	private void AddDefinition(LabelScopeInfo scope) { }

	internal static T CommonNode(T first, T second, Func<T, T> parent) { }

	internal void Define(LabelScopeInfo block) { }

	private bool DefinedIn(LabelScopeInfo scope) { }

	private void EnsureLabel(LightCompiler compiler) { }

	private LabelScopeInfo FirstDefinition() { }

	private bool get_HasDefinitions() { }

	private bool get_HasMultipleDefinitions() { }

	internal BranchLabel GetLabel(LightCompiler compiler) { }

	internal void Reference(LabelScopeInfo block) { }

	internal void ValidateFinish() { }

	private void ValidateJump(LabelScopeInfo reference) { }

}

