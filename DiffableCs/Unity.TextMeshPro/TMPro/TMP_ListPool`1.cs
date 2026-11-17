namespace TMPro;

internal static class TMP_ListPool`1
{
	[CompilerGenerated]
	private sealed class <MouseDragOutsideRect>d__316 : Func<Vector2, Vector3>, T, Func<ActionBinding, IEnumerable<string>>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TMP_InputField <>4__this; //Field offset: 0x20
		public PointerEventData eventData; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <MouseDragOutsideRect>d__316(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static readonly TMP_ObjectPool<List<T>> s_ListPool; //Field offset: 0x0

	private static TMP_ListPool`1() { }

	public static List<T> Get() { }

	public static void Release(List<T> toRelease) { }

}

