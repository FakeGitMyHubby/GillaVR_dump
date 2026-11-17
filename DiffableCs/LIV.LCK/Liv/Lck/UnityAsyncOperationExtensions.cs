namespace Liv.Lck;

[Extension]
public static class UnityAsyncOperationExtensions
{
	[CompilerGenerated]
	private sealed class <CaptureLoopCoroutine>d__24 : IComparable<OpenXRApiVersion>, T, IComparable<OpenXRResultStatus>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckVideoCapturer <>4__this; //Field offset: 0x20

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
		public <CaptureLoopCoroutine>d__24(int <>1__state) { }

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


	[Extension]
	public static Task AsTask(AsyncOperation op) { }

}

