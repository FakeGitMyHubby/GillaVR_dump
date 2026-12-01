namespace System.Runtime.CompilerServices;

public class CallSite`1 : CallSite
{
	private sealed class <GetEnumeratorWorker>d__7 : T, List<Recorder>, T
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<T, T> <>2__current; //Field offset: 0x0
		public HybridReferenceDictionary<T, T> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private KeyValuePair<T, T> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 48
		}

		public <GetEnumeratorWorker>d__7(int <>1__state) { }

		private bool MoveNext() { }

		private KeyValuePair<T, T> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static TValue s_cachedUpdate; //Field offset: 0x0
	private static TValue s_cachedNoMatch; //Field offset: 0x0
	public TValue Target; //Field offset: 0x0
	internal TValue[] Rules; //Field offset: 0x0

	public TValue Update
	{
		 get { } //Length: 56
	}

	private CallSite`1(CallSiteBinder binder) { }

	private CallSite`1() { }

	internal void AddRule(TValue newRule) { }

	private static Expression Convert(Expression arg, Type type) { }

	public static CallSite<TValue> Create(CallSiteBinder binder) { }

	private TValue CreateCustomNoMatchDelegate(MethodInfo invoke) { }

	private TValue CreateCustomUpdateDelegate(MethodInfo invoke) { }

	internal CallSite<TValue> CreateMatchMaker() { }

	public TValue get_Update() { }

	private TValue GetUpdateDelegate() { }

	private TValue GetUpdateDelegate(ref TValue addr) { }

	internal TValue MakeUpdateDelegate() { }

	internal void MoveRule(int i) { }

}

