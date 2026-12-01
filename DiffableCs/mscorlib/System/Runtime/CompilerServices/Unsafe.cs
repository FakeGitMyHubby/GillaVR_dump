namespace System.Runtime.CompilerServices;

internal static class Unsafe
{

	public static TValue Add(ref TValue source, int elementOffset) { }

	public static T Add(ref T source, nint elementOffset) { }

	public static void* Add(void* source, int elementOffset) { }

	internal static T AddByteOffset(ref T source, ulong byteOffset) { }

	public static T AddByteOffset(ref T source, nint byteOffset) { }

	public static bool AreSame(ref T left, ref T right) { }

	public static T As(object o) { }

	public static T As(ref T source) { }

	public static void* AsPointer(ref TFrom value) { }

	public static T AsRef(in T source) { }

	public static TTo AsRef(void* source) { }

	public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount) { }

	public static bool IsAddressLessThan(ref T left, ref T right) { }

	public static T Read(void* source) { }

	public static T ReadUnaligned(ref byte source) { }

	public static int SizeOf() { }

	public static void WriteUnaligned(ref byte destination, T value) { }

}

