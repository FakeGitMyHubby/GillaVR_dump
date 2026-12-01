namespace Unity.Collections.LowLevel.Unsafe;

public static class NativeSliceUnsafeUtility
{

	public static NativeSlice<T> ConvertExistingDataToNativeSlice(void* dataPointer, int stride, int length) { }

	public static void* GetUnsafePtr(NativeSlice<T> nativeSlice) { }

	public static void* GetUnsafeReadOnlyPtr(NativeSlice<T> nativeSlice) { }

}

