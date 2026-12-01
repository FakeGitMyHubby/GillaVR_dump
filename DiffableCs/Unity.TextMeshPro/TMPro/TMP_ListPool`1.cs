namespace TMPro;

internal static class TMP_ListPool`1
{
	private sealed class <MouseDragOutsideRect>d__316 : T, List<int>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TMP_InputField <>4__this; //Field offset: 0x20
		public PointerEventData eventData; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <MouseDragOutsideRect>d__316(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static readonly TMP_ObjectPool<List<T>> s_ListPool; //Field offset: 0x0

	private static TMP_ListPool`1() { }

	public static List<T> Get() { }

	public static void Release(List<T> toRelease) { }

}

