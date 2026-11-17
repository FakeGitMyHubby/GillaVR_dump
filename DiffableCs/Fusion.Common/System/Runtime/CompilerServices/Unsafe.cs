namespace System.Runtime.CompilerServices;

internal static class Unsafe
{

	public static T Add(ref T source, int elementOffset) { }

	public static TTo As(ref TFrom source) { }

	[Obsolete("This is likely to give code which will break with a moving GC. Prefer keeping ref or pinning.")]
	public static void* AsPointer(ref T value) { }

	public static T AsRef(void* source) { }

	public static T AsRef(in T source) { }

	public static void CopyBlock(ref byte destination, in byte source, uint byteCount) { }

	public static void CopyBlock(void* destination, void* source, uint byteCount) { }

	public static void CopyBlockUnaligned(void* destination, void* source, uint byteCount) { }

	public static void CopyBlockUnaligned(ref byte destination, in byte source, uint byteCount) { }

	public static void InitBlock(void* startAddress, byte value, uint byteCount) { }

	public static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount) { }

	public static T Read(void* source) { }

	public static T ReadUnaligned(void* source) { }

	public static T ReadUnaligned(ref byte source) { }

	public static int SizeOf() { }

	public static void SkipInit(out T value) { }

	public static void Write(void* destination, T value) { }

	public static void WriteUnaligned(ref byte destination, T value) { }

	public static void WriteUnaligned(void* destination, T value) { }

}

