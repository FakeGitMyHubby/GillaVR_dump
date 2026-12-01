namespace Unity.Collections.NotBurstCompatible;

public static class Extensions
{

	public static void CopyFromNBC(NativeList<T> list, T[] array) { }

	public static T[] ToArray(NativeHashSet<T> set) { }

	public static T[] ToArray(NativeParallelHashSet<T> set) { }

	public static T[] ToArrayNBC(NativeList<T> list) { }

}

