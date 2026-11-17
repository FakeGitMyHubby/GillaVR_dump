namespace Unity.Collections.LowLevel.Unsafe;

internal sealed class UnsafeParallelMultiHashMapDebuggerTypeProxy`2
{
	private UnsafeParallelMultiHashMap<TKey, TValue> m_Target; //Field offset: 0x0

	public List<ListPair<TKey, List<TValue>>> Items
	{
		 get { } //Length: 1160
	}

	public UnsafeParallelMultiHashMapDebuggerTypeProxy`2(UnsafeParallelMultiHashMap<TKey, TValue> target) { }

	public List<ListPair<TKey, List<TValue>>> get_Items() { }

	public static ValueTuple<NativeArray<TKey>, int> GetUniqueKeyArray(ref UnsafeParallelMultiHashMap<TKey, TValue> hashMap, AllocatorHandle allocator) { }

}

