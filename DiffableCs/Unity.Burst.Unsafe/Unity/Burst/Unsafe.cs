namespace Unity.Burst;

internal static class Unsafe
{

	public static T Add(ref T source, nint elementOffset) { }

	public static void* Add(void* source, int elementOffset) { }

	public static TTo Add(ref TTo source, int elementOffset) { }

	public static T AddByteOffset(ref T source, nint byteOffset) { }

	public static bool AreSame(ref T left, ref T right) { }

	public static T As(ref T source) { }

	public static T As(object o) { }

	public static void* AsPointer(ref T value) { }

	public static T AsRef(ref T source) { }

	public static T AsRef(void* source) { }

	public static nint ByteOffset(ref T origin, ref T target) { }

	public static void Copy(void* destination, ref T source) { }

	public static void Copy(ref T destination, void* source) { }

	public static void CopyBlock(void* destination, void* source, uint byteCount) { }

	public static void CopyBlock(ref byte destination, ref byte source, uint byteCount) { }

	public static void CopyBlockUnaligned(void* destination, void* source, uint byteCount) { }

	public static void CopyBlockUnaligned(ref byte destination, ref byte source, uint byteCount) { }

	public static void InitBlock(void* startAddress, byte value, uint byteCount) { }

	public static void InitBlock(ref byte startAddress, byte value, uint byteCount) { }

	public static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount) { }

	public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount) { }

	public static bool IsAddressGreaterThan(ref T left, ref T right) { }

	public static bool IsAddressLessThan(ref T left, ref T right) { }

	public static T Read(void* source) { }

	public static T ReadUnaligned(ref byte source) { }

	public static T ReadUnaligned(void* source) { }

	public static int SizeOf() { }

	public static T Subtract(ref T source, int elementOffset) { }

	public static void* Subtract(void* source, int elementOffset) { }

	public static T Subtract(ref T source, nint elementOffset) { }

	public static T SubtractByteOffset(ref T source, nint byteOffset) { }

	public static TFrom Unbox(object box) { }

	public static void Write(void* destination, T value) { }

	public static void WriteUnaligned(ref byte destination, T value) { }

	public static void WriteUnaligned(void* destination, T value) { }

}

