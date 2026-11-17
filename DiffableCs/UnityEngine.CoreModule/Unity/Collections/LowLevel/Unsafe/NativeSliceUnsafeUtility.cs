namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
public static class NativeSliceUnsafeUtility
{

	public static NativeSlice<T> ConvertExistingDataToNativeSlice(void* dataPointer, int stride, int length) { }

	[Extension]
	public static void* GetUnsafePtr(NativeSlice<T> nativeSlice) { }

	[Extension]
	public static void* GetUnsafeReadOnlyPtr(NativeSlice<T> nativeSlice) { }

}

