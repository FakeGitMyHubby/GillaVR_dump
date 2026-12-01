namespace Unity.Collections;

public static class CollectionHelper
{
	internal struct LongDoubleUnion
	{
		internal long longValue; //Field offset: 0x0
		internal double doubleValue; //Field offset: 0x0

	}

	internal static class Try_000000E3$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(nint state, ref Block block) { }

	}

	public const int CacheLineSize = null; //Field offset: 0x0

	public static int Align(int size, int alignmentPowerOfTwo) { }

	public static long Align(long size, int alignmentPowerOfTwo) { }

	public static ulong Align(ulong size, ulong alignmentPowerOfTwo) { }

	internal static void* AlignPointer(void* ptr, int alignmentPowerOfTwo) { }

	internal static int AssumePositive(int value) { }

	internal static void CheckAllocator(AllocatorHandle allocator) { }

	internal static void CheckCapacityInRange(int capacity, int length) { }

	internal static void CheckCapacityInRange(int capacity, int maxCapacity, int length) { }

	private static void CheckConvertArguments(int length) { }

	internal static void CheckIndexInRange(int index, int length) { }

	internal static void CheckIntPositivePowerOfTwo(int value) { }

	internal static void CheckIsUnmanaged() { }

	public static void CheckReflectionDataCorrect(nint reflectionData) { }

	private static void CheckReflectionDataCorrectInternal(nint reflectionData, ref bool burstCompiled) { }

	internal static void CheckUlongPositivePowerOfTwo(ulong value) { }

	public static NativeArray<T> ConvertExistingDataToNativeArray(void* dataPointer, int length, AllocatorHandle allocator, bool setTempMemoryHandle = null) { }

	public static NativeArray<T> ConvertExistingNativeListToNativeArray(ref NativeList<T> nativeList, int length, AllocatorHandle allocator) { }

	public static NativeArray<T> CreateNativeArray(T[] array, ref T allocator) { }

	public static NativeArray<U> CreateNativeArray(NativeArray<U> array, AllocatorHandle allocator) { }

	public static NativeArray<T> CreateNativeArray(int length, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public static NativeArray<T> CreateNativeArray(T[] array, AllocatorHandle allocator) { }

	public static NativeArray<T> CreateNativeArray(int length, ref T allocator, NativeArrayOptions options = null) { }

	public static NativeParallelMultiHashMap<T, T> CreateNativeParallelMultiHashMap(int length, ref TKey allocator) { }

	public static void Dispose(NativeArray<U> nativeArray) { }

	public static void DisposeNativeArray(NativeArray<T> nativeArray, AllocatorHandle allocator) { }

	public static uint Hash(void* ptr, int bytes) { }

	public static bool IsAligned(void* p, int alignmentPowerOfTwo) { }

	public static bool IsAligned(ulong offset, int alignmentPowerOfTwo) { }

	public static bool IsPowerOfTwo(int value) { }

	public static int Log2Ceil(int value) { }

	public static int Log2Floor(int value) { }

	internal static bool ShouldDeallocate(AllocatorHandle allocator) { }

	internal static void WriteLayout(Type type) { }

}

