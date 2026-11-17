namespace Fusion;

[Obsolete("No longer used. Use FusionUnsafe instead.")]
public static class Native
{
	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int CACHE_LINE_SIZE = null; //Field offset: 0x0
	private const int SentinelLeadingSize = null; //Field offset: 0x0
	private const int SentinelTrailingSize = null; //Field offset: 0x0
	private const ulong SentinelLeadingPattern = null; //Field offset: 0x0
	private const ulong SentinelTrailingPattern = null; //Field offset: 0x0

	public static void* AlignPointer(void* pointer, int alignment) { }

	public static void ArrayClear(T* ptr, int size) { }

	public static int ArrayCompare(T* ptr1, T* ptr2, int size) { }

	public static void ArrayCopy(void* source, int sourceIndex, void* destination, int destinationIndex, int count, int elementStride) { }

	internal static object Box(T* ptr) { }

	public static int CopyFromArray(void* destination, T[] source) { }

	public static int CopyToArray(T[] destination, void* source) { }

	public static T* DoubleArray(T* array, int currentLength) { }

	public static T** DoublePtrArray(T** array, int currentLength) { }

	public static T Empty() { }

	public static void* Expand(void* buffer, int currentSize, int newSize) { }

	public static T* ExpandArray(T* array, int currentLength, int newLength) { }

	public static T** ExpandPtrArray(T** array, int currentLength, int newLength) { }

	public static void Free(ref UniquePtr memory) { }

	private static void Free(void* memory) { }

	public static void Free(ref void* memory) { }

	public static void Free(ref T* memory) { }

	public static void Free(ref T** memory) { }

	public static int GetAlignment() { }

	public static int GetAlignment(int stride) { }

	public static int GetFieldOffset(FieldInfo fi) { }

	public static int GetLengthPrefixedUTF8ByteCount(string str) { }

	public static int GetMaxAlignment(int a, int b) { }

	public static int GetMaxAlignment(int a, int b, int c, int d) { }

	public static int GetMaxAlignment(int a, int b, int c) { }

	public static int GetMaxAlignment(int a, int b, int c, int d, int e) { }

	[Conditional("ENABLE_NATIVE_ALLOC_SENTINELS")]
	private static void InitBlockSentinels(nint memory, int size) { }

	public static bool IsAligned(int stride, int alignment) { }

	public static bool IsPointerAligned(void* pointer, int alignment) { }

	public static T* Malloc() { }

	public static void* Malloc(int size) { }

	public static void* MallocAndClear(int size) { }

	public static T* MallocAndClear() { }

	public static T* MallocAndClearArray(int length) { }

	public static void* MallocAndClearArray(int stride, int length) { }

	public static T* MallocAndClearArrayMin1(int length) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, out void* ptr0, out void* ptr1, out void* ptr2, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, out void* ptr0, out void* ptr1, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, int size10, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, out void* ptr10, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, int alignment = null) { }

	public static int MallocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, int size10, int size11, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, out void* ptr10, out void* ptr11, int alignment = null) { }

	public static T** MallocAndClearPtrArray(int length) { }

	public static T** MallocAndClearPtrArrayMin1(int length) { }

	public static void MemClear(void* ptr, int size) { }

	public static int MemCmp(void* ptr1, void* ptr2, int size) { }

	public static void MemCpy(void* destination, void* source, int size) { }

	public static void MemCpyFast(void* d, void* s, int size) { }

	public static void MemMove(void* destination, void* source, int size) { }

	public static int ReadLengthPrefixedUTF8(void* source, out string result) { }

	public static byte* ReferenceToPointer(ref T obj) { }

	public static int RoundBitsUpTo32(int bits) { }

	public static int RoundBitsUpTo64(int bits) { }

	public static long RoundToAlignment(long stride, int alignment) { }

	public static int RoundToAlignment(int stride, int alignment) { }

	public static int RoundToMaxAlignment(int stride) { }

	public static int SizeOf(Type t) { }

	[Conditional("ENABLE_NATIVE_ALLOC_SENTINELS")]
	public static void ValidateBlockSentinels(nint memory, int size) { }

	public static int WordCount(int stride, int wordSize) { }

	public static int WriteLengthPrefixedUTF8(void* destination, string str) { }

}

