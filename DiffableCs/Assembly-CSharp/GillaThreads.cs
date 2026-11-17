//Type is in global namespace

public static class GillaThreads
{
	[CompilerGenerated]
	private sealed class <Wrap>d__151 : T, T, T, TKey, T
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string body; //Field offset: 0x28
		public string <>3__body; //Field offset: 0x30
		public GillaTerms <>4__this; //Field offset: 0x38
		private int width; //Field offset: 0x40
		public int <>3__width; //Field offset: 0x44
		private StringBuilder <line>5__2; //Field offset: 0x48
		private string[] <>7__wrap2; //Field offset: 0x50
		private int <>7__wrap3; //Field offset: 0x58
		private string <word>5__5; //Field offset: 0x60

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
		public <Wrap>d__151(int <>1__state) { }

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

	public static readonly int Most; //Field offset: 0x0
	private static readonly Limited scheduler; //Field offset: 0x8
	private static readonly TaskFactory factory; //Field offset: 0x10

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"done", "ms", "longest"})]
	public static ValueTuple<int, double, double> Done
	{
		 get { } //Length: 440
	}

	public static int MostWaiting
	{
		 get { } //Length: 356
	}

	public static int Running
	{
		 get { } //Length: 108
	}

	public static TaskScheduler Scheduler
	{
		 get { } //Length: 88
	}

	public static int Waiting
	{
		 get { } //Length: 384
	}

	private static GillaThreads() { }

	public static void ClearCounts() { }

	public static ValueTuple<int, double, double> get_Done() { }

	public static int get_MostWaiting() { }

	public static int get_Running() { }

	public static TaskScheduler get_Scheduler() { }

	public static int get_Waiting() { }

	public static Task<T> Run(Func<T> work) { }

	public static Task<T> Run(Func<T> work, CancellationToken drop) { }

	public static Task Run(Action work) { }

}

