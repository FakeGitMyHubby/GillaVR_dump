namespace System.Linq.Expressions.Interpreter;

[DefaultMember("Item")]
internal class HybridReferenceDictionary`2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, bool> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <MakeDelegate>b__1_0(Type t) { }

	}

	private KeyValuePair<TKey, TValue>[] _keysAndValues; //Field offset: 0x0
	private Dictionary<TKey, TValue> _dict; //Field offset: 0x0

	public TValue Item
	{
		 get { } //Length: 168
		 set { } //Length: 552
	}

	public HybridReferenceDictionary`2() { }

	public bool ContainsKey(TKey key) { }

	public TValue get_Item(TKey key) { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	[IteratorStateMachine(typeof(<GetEnumeratorWorker>d__7))]
	private IEnumerator<KeyValuePair<TKey, TValue>> GetEnumeratorWorker() { }

	public void Remove(TKey key) { }

	public void set_Item(TKey key, TValue value) { }

	public bool TryGetValue(TKey key, out TValue value) { }

}

