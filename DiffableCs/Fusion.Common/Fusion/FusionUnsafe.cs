namespace Fusion;

public static class FusionUnsafe
{
	private static class UnixNative
	{
		private const string DllName = null; //Field offset: 0x0
		public const int RTLD_LAZY = null; //Field offset: 0x0
		public const int RTLD_NOW = null; //Field offset: 0x0

		public static int dlclose(nint handle) { }

		public static nint dlerror() { }

		public static nint dlopen(string fileName, int flags) { }

		public static nint dlsym(nint handle, string symbol) { }

	}

	private const int MaxAllocSize = null; //Field offset: 0x0
	public const int DefaultAlignment = null; //Field offset: 0x0

	public static void* Alloc(int size, int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static T* Alloc(int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static void* AllocAndClear(int size, int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static T* AllocAndClear(int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static T* AllocAndClearArray(int count, int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static void* AllocAndClearArray(int count, int elementSize, int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, int size10, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, out void* ptr10, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, int size9, int size10, int size11, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, out void* ptr9, out void* ptr10, out void* ptr11, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, out void* ptr0, out void* ptr1, out void* ptr2, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, int size2, int size3, int size4, int size5, int size6, int size7, int size8, out void* ptr0, out void* ptr1, out void* ptr2, out void* ptr3, out void* ptr4, out void* ptr5, out void* ptr6, out void* ptr7, out void* ptr8, int align = null) { }

	public static int AllocAndClearBlock(int size0, int size1, out void* ptr0, out void* ptr1, int align = null) { }

	public static T** AllocAndClearPtrArray(int capacity, int align = null, string callerFilePath = null, int callerLineNumber = null) { }

	private static void* AllocInternal(int size, int align) { }

	internal static object Box(T* ptr) { }

	public static void Clear(Span<T> span) { }

	public static void Clear(void* ptr, int size) { }

	public static int Compare(nint ptr1, nint ptr2, nuint size) { }

	public static int Compare(void* ptr1, void* ptr2, int size) { }

	public static void Copy(void* destination, void* source, int size) { }

	public static void Copy(Span<T> destination, ReadOnlySpan<T> source) { }

	public static void Copy(nint destination, nint source, nuint size) { }

	public static void Copy(T* destination, ReadOnlySpan<T> source) { }

	public static void Copy(Span<T> destination, T* source) { }

	public static void CopyToExact(Span<T> destination, ReadOnlySpan<T> source) { }

	public static void* Expand(void* buffer, int currentSize, int newSize, string callerFilePath = null, int callerLineNumber = null) { }

	public static T* ExpandArray(T* buffer, int currentSize, int newSize, string callerFilePath = null, int callerLineNumber = null) { }

	public static T** ExpandPtrArray(T** buffer, int currentSize, int newSize, string callerFilePath = null, int callerLineNumber = null) { }

	public static void Free(ref T** ptr) { }

	public static void Free(ref void* ptr) { }

	public static void Free(void* ptr) { }

	public static void Free(ref T* ptr) { }

	private static void FreeInternal(void* memory) { }

	internal static ValueTuple<nint, FusionUnsafeAllocInfo>[] GetAllAllocs() { }

	internal static int GetArrayElementAlign(int elementSize) { }

	public static int GetFieldOffset(FieldInfo fi) { }

	public static FusionUnsafeAllocResult GetMemoryTrackingResult() { }

	internal static int GetWordCount(int stride) { }

	public static int GetWordCount(int stride, int wordSize) { }

	public static bool IsAligned(nint value, int align = null) { }

	public static bool IsAligned(void* value, int align = null) { }

	internal static bool IsUnderStackAllocThreshold(int count) { }

	public static int MakeAligned(int value) { }

	public static nint MakeAligned(nint value, int align) { }

	public static int MakeAligned(int value, int align) { }

	public static void Move(nint destination, nint source, nuint size) { }

	public static void Move(void* destination, void* source, int size) { }

	[Obsolete("This is likely to give code which will break with a moving GC. Prefer keeping ref or pinning.")]
	public static byte* ReferenceToPointer(ref T obj) { }

	public static T ReinterpretBytes(Span<byte> bytes) { }

	public static T ReinterpretWords(Span<int> words) { }

	public static T ReinterpretWords(Span<int> words, int offset) { }

	public static T Replace(ref T a, T value) { }

	public static T Replace(T* a, T value) { }

	public static void Set(nint ptr, byte value, nuint count) { }

	public static void Set(void* ptr, byte value, int size) { }

	public static void SetMemoryTrackingMode(FusionUnsafeTrackingMode mode) { }

	public static int SizeOf(Type t) { }

	public static void Swap(void* a, void* b, int count) { }

	public static void Swap(T* a, T* b) { }

	public static void Swap(ref T a, ref T b) { }

	private static void ThrowIfSizeInvalid(int size) { }

	public static bool TryFree(void* ptr) { }

	public static bool TryFree(void* ptr, out FusionUnsafeAllocInfo allocInfo) { }

	internal static bool TryGetAllocInfo(void* ptr, out FusionUnsafeAllocInfo allocInfo) { }

}

