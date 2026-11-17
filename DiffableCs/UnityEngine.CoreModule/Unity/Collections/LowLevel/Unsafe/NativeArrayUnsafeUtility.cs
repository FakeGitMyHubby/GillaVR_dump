namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
public static class NativeArrayUnsafeUtility
{

	public static NativeArray<T> ConvertExistingDataToNativeArray(void* dataPointer, int length, Allocator allocator) { }

	public static NativeArray<T> ConvertExistingDataToNativeArray(Span<T> data, Allocator allocator) { }

	public static void* GetUnsafeBufferPointerWithoutChecks(NativeArray<T> nativeArray) { }

	[Extension]
	public static void* GetUnsafePtr(NativeArray<T> nativeArray) { }

	[Extension]
	public static void* GetUnsafeReadOnlyPtr(NativeArray<T> nativeArray) { }

	[Extension]
	public static void* GetUnsafeReadOnlyPtr(ReadOnly<T> nativeArray) { }

}

