namespace Unity.Collections.LowLevel.Unsafe;

internal sealed class UnsafeHashMapDebuggerTypeProxy`2
{
	private HashMapHelper<TKey> Data; //Field offset: 0x0

	public List<Pair<TKey, TValue>> Items
	{
		 get { } //Length: 904
	}

	public UnsafeHashMapDebuggerTypeProxy`2(UnsafeHashMap<TKey, TValue> target) { }

	public UnsafeHashMapDebuggerTypeProxy`2(ReadOnly<TKey, TValue> target) { }

	public List<Pair<TKey, TValue>> get_Items() { }

}

