namespace System.Runtime.CompilerServices;

internal static class Unsafe
{

	public static THandler Add(ref THandler source, int elementOffset) { }

	public static T As(ref TEncryption source) { }

	public static void* AsPointer(ref TFrom value) { }

	public static TTo AsRef(void* source) { }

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

