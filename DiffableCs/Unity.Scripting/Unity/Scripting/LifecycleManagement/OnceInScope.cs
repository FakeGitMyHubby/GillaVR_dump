namespace Unity.Scripting.LifecycleManagement;

internal static class OnceInScope
{
	private sealed class <get_RequiredOuterScopes>d__9 : T, PlayFabRequestEvent<LinkAppleRequest>, T, PlayFabRequestEvent<LinkBattleNetAccountRequest>, T
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public LifecycleScopeBase <>4__this; //Field offset: 0x28
		private Enumerator<string> <>7__wrap1; //Field offset: 0x30
		private ImplicitLifecycleScope[] <>7__wrap2; //Field offset: 0x48
		private int <>7__wrap3; //Field offset: 0x50

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <get_RequiredOuterScopes>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}


	public static Action OnceIn(Action todo, Type scopeType) { }

	public static Action OnceIn(Action todo) { }

	public static Action OnceInCodeLoaded(Action todo) { }

}

