namespace Unity.Collections.LowLevel.Unsafe;

internal struct UnsafeParallelHashMapBase`2
{
	private const int SentinelRefilling = null; //Field offset: 0x0
	private const int SentinelSwapInProgress = null; //Field offset: 0x0

	internal static void AddAtomicMulti(UnsafeParallelHashMapData* data, TValue key, TValueEQ item, int threadIndex) { }

	internal static int AllocEntry(UnsafeParallelHashMapData* data, int threadIndex) { }

	private static void CheckIndexOutOfBounds(UnsafeParallelHashMapData* data, int idx) { }

	private static void CheckOutOfCapacity(int idx, int keyCapacity) { }

	internal static void Clear(UnsafeParallelHashMapData* data) { }

	internal static void FreeEntry(UnsafeParallelHashMapData* data, int idx, int threadIndex) { }

	internal static int Remove(UnsafeParallelHashMapData* data, TValue key, bool isMultiHashMap) { }

	internal static void Remove(UnsafeParallelHashMapData* data, NativeParallelMultiHashMapIterator<TValue> it) { }

	internal static void RemoveKeyValue(UnsafeParallelHashMapData* data, TValue key, TKey value) { }

	internal static bool SetValue(UnsafeParallelHashMapData* data, ref NativeParallelMultiHashMapIterator<TValue> it, ref TValueEQ item) { }

	private static void ThrowFull() { }

	private static void ThrowInvalidIterator() { }

	internal static bool TryAdd(UnsafeParallelHashMapData* data, TValue key, TValueEQ item, bool isMultiHashMap, AllocatorHandle allocation) { }

	internal static bool TryAddAtomic(UnsafeParallelHashMapData* data, TValue key, TValueEQ item, int threadIndex) { }

	internal static bool TryGetFirstValueAtomic(UnsafeParallelHashMapData* data, TValue key, out TValueEQ item, out NativeParallelMultiHashMapIterator<TValue> it) { }

	internal static bool TryGetNextValueAtomic(UnsafeParallelHashMapData* data, out TValueEQ item, ref NativeParallelMultiHashMapIterator<TValue> it) { }

}

