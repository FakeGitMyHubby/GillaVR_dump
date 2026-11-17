namespace Unity.Collections;

internal sealed class NativeParallelHashMapDebuggerTypeProxy`2
{
	private UnsafeParallelHashMap<TKey, TValue> m_Target; //Field offset: 0x0

	public List<Pair<TKey, TValue>> Items
	{
		 get { } //Length: 904
	}

	public NativeParallelHashMapDebuggerTypeProxy`2(NativeParallelHashMap<TKey, TValue> target) { }

	internal NativeParallelHashMapDebuggerTypeProxy`2(ReadOnly<TKey, TValue> target) { }

	public List<Pair<TKey, TValue>> get_Items() { }

}

