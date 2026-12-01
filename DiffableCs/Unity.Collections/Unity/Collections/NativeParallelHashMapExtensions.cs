namespace Unity.Collections;

public static class NativeParallelHashMapExtensions
{

	public static ValueTuple<NativeArray<TValue>, int> GetUniqueKeyArray(UnsafeParallelMultiHashMap<TValue, T> container, AllocatorHandle allocator) { }

	public static ValueTuple<NativeArray<TKey>, int> GetUniqueKeyArray(NativeParallelMultiHashMap<TKey, TValue> container, AllocatorHandle allocator) { }

	public static UnsafeParallelHashMapBucketData GetUnsafeBucketData(NativeParallelHashMap<TKey, TValue> container) { }

	public static UnsafeParallelHashMapBucketData GetUnsafeBucketData(NativeParallelMultiHashMap<TKey, TValue> container) { }

	public static void Remove(NativeParallelMultiHashMap<TKey, TValue> container, TKey key, TValue value) { }

	public static int Unique(NativeArray<TKey> array) { }

}

