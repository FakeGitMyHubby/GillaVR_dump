namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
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

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(nint state, ref Block block) { }

	}

	public const int CacheLineSize = null; //Field offset: 0x0

	public static int Align(int size, int alignmentPowerOfTwo) { }

	public static long Align(long size, int alignmentPowerOfTwo) { }

	public static ulong Align(ulong size, ulong alignmentPowerOfTwo) { }

	internal static void* AlignPointer(void* ptr, int alignmentPowerOfTwo) { }

	internal static int AssumePositive(int value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckAllocator(AllocatorHandle allocator) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckCapacityInRange(int capacity, int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckCapacityInRange(int capacity, int maxCapacity, int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckConvertArguments(int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckIndexInRange(int index, int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckIntPositivePowerOfTwo(int value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	[GenerateTestsForBurstCompatibility(RequiredUnityDefine = "ENABLE_UNITY_COLLECTIONS_CHECKS", GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(Unity.Collections.NativeArray`1<System.Int32>)})]
	internal static void CheckIsUnmanaged() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	[GenerateTestsForBurstCompatibility(RequiredUnityDefine = "ENABLE_UNITY_COLLECTIONS_CHECKS", GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(DummyJob)})]
	public static void CheckReflectionDataCorrect(nint reflectionData) { }

	[BurstDiscard]
	[Conditional("UNITY_DOTS_DEBUG")]
	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckReflectionDataCorrectInternal(nint reflectionData, ref bool burstCompiled) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckUlongPositivePowerOfTwo(ulong value) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static NativeArray<T> ConvertExistingDataToNativeArray(void* dataPointer, int length, AllocatorHandle allocator, bool setTempMemoryHandle = null) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static NativeArray<T> ConvertExistingNativeListToNativeArray(ref NativeList<T> nativeList, int length, AllocatorHandle allocator) { }

	[ExcludeFromBurstCompatTesting("Managed array")]
	public static NativeArray<T> CreateNativeArray(T[] array, ref U allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static NativeArray<T> CreateNativeArray(NativeArray<T> array, AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static NativeArray<T> CreateNativeArray(int length, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	[ExcludeFromBurstCompatTesting("Managed array")]
	public static NativeArray<T> CreateNativeArray(T[] array, AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(AllocatorHandle)})]
	public static NativeArray<T> CreateNativeArray(int length, ref U allocator, NativeArrayOptions options = null) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int), typeof(AllocatorHandle)})]
	public static NativeParallelMultiHashMap<TKey, TValue> CreateNativeParallelMultiHashMap(int length, ref U allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static void Dispose(NativeArray<T> nativeArray) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static void DisposeNativeArray(NativeArray<T> nativeArray, AllocatorHandle allocator) { }

	public static uint Hash(void* ptr, int bytes) { }

	public static bool IsAligned(void* p, int alignmentPowerOfTwo) { }

	public static bool IsAligned(ulong offset, int alignmentPowerOfTwo) { }

	public static bool IsPowerOfTwo(int value) { }

	public static int Log2Ceil(int value) { }

	public static int Log2Floor(int value) { }

	internal static bool ShouldDeallocate(AllocatorHandle allocator) { }

	[ExcludeFromBurstCompatTesting("Used only for debugging, and uses managed strings")]
	internal static void WriteLayout(Type type) { }

}

