namespace Unity.Collections.LowLevel.Unsafe;

public static class NativeArrayUnsafeUtility
{

	public static NativeArray<T> ConvertExistingDataToNativeArray(void* dataPointer, int length, Allocator allocator) { }

	public static NativeArray<T> ConvertExistingDataToNativeArray(Span<T> data, Allocator allocator) { }

	public static void* GetUnsafeBufferPointerWithoutChecks(NativeArray<T> nativeArray) { }

	public static void* GetUnsafePtr(NativeArray<T> nativeArray) { }

	public static void* GetUnsafeReadOnlyPtr(NativeArray<T> nativeArray) { }

	public static void* GetUnsafeReadOnlyPtr(ReadOnly<T> nativeArray) { }

}

