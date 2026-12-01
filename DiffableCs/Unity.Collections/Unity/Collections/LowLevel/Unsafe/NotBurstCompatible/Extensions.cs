namespace Unity.Collections.LowLevel.Unsafe.NotBurstCompatible;

public static class Extensions
{

	public static void AddNBC(ref UnsafeAppendBuffer buffer, string value) { }

	public static void ReadNextNBC(ref Reader reader, out string value) { }

	public static T[] ToArray(UnsafeParallelHashSet<T> set) { }

	public static byte[] ToBytesNBC(ref UnsafeAppendBuffer buffer) { }

}

