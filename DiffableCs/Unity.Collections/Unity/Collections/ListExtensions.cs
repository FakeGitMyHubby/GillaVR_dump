namespace Unity.Collections;

public static class ListExtensions
{

	public static void RemoveAtSwapBack(List<T> list, int index) { }

	public static bool RemoveSwapBack(List<T2> list, T2 value) { }

	public static bool RemoveSwapBack(List<T1> list, Predicate<T1> matcher) { }

	public static NativeArray<T> ToNativeArray(List<T> list, AllocatorHandle allocator) { }

	public static NativeList<T> ToNativeList(List<T> list, AllocatorHandle allocator) { }

}

