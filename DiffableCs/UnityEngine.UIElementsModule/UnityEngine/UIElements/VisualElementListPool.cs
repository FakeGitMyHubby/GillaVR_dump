namespace UnityEngine.UIElements;

internal static class VisualElementListPool
{
	[CompilerGenerated]
	private sealed class <EnumerateEnclosingNamespaces>d__0 : T2, T, TKeyReaderWriter, T, T1
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string fullTypeName; //Field offset: 0x28
		public string <>3__fullTypeName; //Field offset: 0x30
		private int <lastDot>5__2; //Field offset: 0x38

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
		public <EnumerateEnclosingNamespaces>d__0(int <>1__state) { }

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

	private static ObjectPool<List<VisualElement>> pool; //Field offset: 0x0

	private static VisualElementListPool() { }

	public static List<VisualElement> Copy(List<VisualElement> elements) { }

	public static List<VisualElement> Get(int initialCapacity = null) { }

	public static void Release(List<VisualElement> elements) { }

}

