namespace Unity.Collections;

public static class NativeListExtensions
{

	public static bool ArraysEqual(NativeArray<T> container, in NativeList<T> other) { }

	public static bool ArraysEqual(NativeList<T> container, in NativeArray<T> other) { }

	public static bool ArraysEqual(NativeList<T> container, in NativeList<T> other) { }

	public static bool ArraysEqual(NativeList<T> container, in UnsafeList<T> other) { }

}

