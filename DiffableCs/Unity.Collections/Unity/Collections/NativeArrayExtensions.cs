namespace Unity.Collections;

public static class NativeArrayExtensions
{
	internal struct Array
	{

		internal static void Clear(T* pointer, long count) { }

		internal static void Copy(T* dest, T* src, long count) { }

		internal static void Set(T* pointer, long count, T t = null) { }

	}


	public static bool ArraysEqual(NativeArray<T> container, NativeArray<T> other) { }

	private static void CheckReinterpretSize(ref NativeArray<U> array) { }

	public static bool Contains(NativeArray<T> container, T value) { }

	public static bool Contains(T* ptr, int length, U value) { }

	public static bool Contains(ReadOnlySpan<T> roSpan, U value) { }

	public static bool Contains(ReadOnly<T> container, U value) { }

	public static bool Contains(NativeList<T> container, U value) { }

	public static void CopyFrom(ref NativeArray<T> container, NativeList<T> other) { }

	public static void CopyFrom(ref NativeArray<U> container, in NativeHashSet<U> other) { }

	public static void CopyFrom(ref NativeArray<T> container, in UnsafeHashSet<T> other) { }

	internal static void DisposeCheckAllocator(ref NativeArray<T> array) { }

	public static int IndexOf(NativeList<T> container, U value) { }

	public static int IndexOf(ReadOnly<T> container, U value) { }

	public static int IndexOf(T* ptr, int length, U value) { }

	public static int IndexOf(ReadOnlySpan<T> roSpan, U value) { }

	public static int IndexOf(NativeArray<T> container, U value) { }

	internal static void Initialize(ref NativeArray<U> array, int length, ref T allocator, NativeArrayOptions options = null) { }

	internal static void Initialize(ref NativeArray<T> array, int length, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public static NativeArray<T> Reinterpret(NativeArray<T> array) { }

}

