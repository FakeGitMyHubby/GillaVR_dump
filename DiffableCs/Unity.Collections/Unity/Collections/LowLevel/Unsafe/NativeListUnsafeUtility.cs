namespace Unity.Collections.LowLevel.Unsafe;

public static class NativeListUnsafeUtility
{

	public static void* GetInternalListDataPtrUnchecked(ref NativeList<T> list) { }

	public static T* GetUnsafePtr(NativeList<T> list) { }

	public static T* GetUnsafeReadOnlyPtr(NativeList<T> list) { }

}

