namespace Unity.Collections;

internal sealed class NativeHashMapDebuggerTypeProxy`2
{
	private HashMapHelper<TKey>* Data; //Field offset: 0x0

	public List<Pair<TKey, TValue>> Items
	{
		 get { } //Length: 924
	}

	public NativeHashMapDebuggerTypeProxy`2(NativeHashMap<TKey, TValue> target) { }

	public NativeHashMapDebuggerTypeProxy`2(ReadOnly<TKey, TValue> target) { }

	public List<Pair<TKey, TValue>> get_Items() { }

}

