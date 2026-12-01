//Type is in global namespace

public static class GillaDisplayName
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PlayFabError> <>9__18_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Tick>b__18_1(PlayFabError error) { }

	}

	private sealed class <Corners>d__217 : T, Func<Face, int>, T, Func<GameObject, Stack<GameObject>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private Vector3 <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x20
		private Bounds b; //Field offset: 0x24
		public Bounds <>3__b; //Field offset: 0x3C
		private int <k>5__2; //Field offset: 0x54

		private Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 100
		}

		public <Corners>d__217(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<Vector3> System.Collections.Generic.IEnumerable<UnityEngine.Vector3>.GetEnumerator() { }

		private Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static readonly float[] Waits; //Field offset: 0x0
	private static string done; //Field offset: 0x8
	private static string doneFor; //Field offset: 0x10
	private static bool asking; //Field offset: 0x18
	private static float nextAt; //Field offset: 0x1C
	private static int misses; //Field offset: 0x20

	public static string Done
	{
		 get { } //Length: 120
	}

	public static int Misses
	{
		 get { } //Length: 88
	}

	private static GillaDisplayName() { }

	private static void Forget() { }

	public static string ForPlayFab(string name) { }

	public static string get_Done() { }

	public static int get_Misses() { }

	private static void Missed(PlayFabErrorCode code, string why) { }

	public static void NotSignedIn() { }

	public static void Tick(float now) { }

	private static void Took(string name, string you, bool written) { }

	public static bool TurnedDown(PlayFabErrorCode code) { }

	public static float WaitAfter(int missed) { }

}

