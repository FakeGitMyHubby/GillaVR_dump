namespace UnityEngine.UIElements;

internal static class VisualElementListPool
{
	private sealed class <EnumerateEnclosingNamespaces>d__0 : IEnumerator<KeyValuePair<TValue, T>>, T, IEnumerator<KeyValuePair<TValue, T>>, T, IEnumerator<KeyValuePair<T, T>>
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string fullTypeName; //Field offset: 0x28
		public string <>3__fullTypeName; //Field offset: 0x30
		private int <lastDot>5__2; //Field offset: 0x38

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <EnumerateEnclosingNamespaces>d__0(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static ObjectPool<List<VisualElement>> pool; //Field offset: 0x0

	private static VisualElementListPool() { }

	public static List<VisualElement> Copy(List<VisualElement> elements) { }

	public static List<VisualElement> Get(int initialCapacity = null) { }

	public static void Release(List<VisualElement> elements) { }

}

