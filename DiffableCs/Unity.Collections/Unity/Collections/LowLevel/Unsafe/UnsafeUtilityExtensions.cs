namespace Unity.Collections.LowLevel.Unsafe;

public static class UnsafeUtilityExtensions
{

	public static void* AddressOf(in T value) { }

	public static T AsRef(in T value) { }

	private static void CheckIndexRange(int index, int capacity) { }

	private static void CheckMemSwapOverlap(byte* dst, byte* src, long size) { }

	internal static void MemSwap(void* ptr, void* otherPtr, long size) { }

	public static T ReadArrayElementBoundsChecked(void* source, int index, int capacity) { }

	public static void WriteArrayElementBoundsChecked(void* destination, int index, T value, int capacity) { }

}

