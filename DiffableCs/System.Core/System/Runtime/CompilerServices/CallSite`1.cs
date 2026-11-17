namespace System.Runtime.CompilerServices;

public class CallSite`1 : CallSite
{
	[CompilerGenerated]
	private sealed class <GetEnumeratorWorker>d__7 : IComparable<T>, T, IComparable<T>
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		public HybridReferenceDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 48
		}

		[DebuggerHidden]
		public <GetEnumeratorWorker>d__7(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static T s_cachedUpdate; //Field offset: 0x0
	private static T s_cachedNoMatch; //Field offset: 0x0
	public T Target; //Field offset: 0x0
	internal T[] Rules; //Field offset: 0x0

	public T Update
	{
		 get { } //Length: 56
	}

	private CallSite`1(CallSiteBinder binder) { }

	private CallSite`1() { }

	internal void AddRule(T newRule) { }

	private static Expression Convert(Expression arg, Type type) { }

	public static CallSite<T> Create(CallSiteBinder binder) { }

	private T CreateCustomNoMatchDelegate(MethodInfo invoke) { }

	private T CreateCustomUpdateDelegate(MethodInfo invoke) { }

	internal CallSite<T> CreateMatchMaker() { }

	public T get_Update() { }

	private T GetUpdateDelegate() { }

	private T GetUpdateDelegate(ref T addr) { }

	internal T MakeUpdateDelegate() { }

	internal void MoveRule(int i) { }

}

