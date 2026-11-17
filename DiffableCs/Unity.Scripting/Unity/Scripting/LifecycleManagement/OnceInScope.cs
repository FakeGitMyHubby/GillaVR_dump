namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal static class OnceInScope
{
	[CompilerGenerated]
	private sealed class <get_RequiredOuterScopes>d__9 : IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public LifecycleScopeBase <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<string> <>7__wrap1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ImplicitLifecycleScope[] <>7__wrap2; //Field offset: 0x48
		private int <>7__wrap3; //Field offset: 0x50

		private string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <get_RequiredOuterScopes>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}


	public static Action OnceIn(Action todo, Type scopeType) { }

	public static Action OnceIn(Action todo) { }

	public static Action OnceInCodeLoaded(Action todo) { }

}

