namespace Unity.Collections.LowLevel.Unsafe;

public static class UnsafeListExtensions
{

	public static bool ArraysEqual(UnsafeList<T> container, in UnsafeList<T> other) { }

	public static bool Contains(UnsafeList<T> container, U value) { }

	public static bool Contains(ReadOnly<T> container, U value) { }

	public static bool Contains(ParallelReader<T> container, U value) { }

	public static int IndexOf(UnsafeList<T> container, T value) { }

	public static int IndexOf(ReadOnly<T> container, U value) { }

	public static int IndexOf(ParallelReader<T> container, U value) { }

}

