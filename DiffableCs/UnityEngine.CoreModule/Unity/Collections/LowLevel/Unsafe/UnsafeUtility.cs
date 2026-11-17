namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility", 2)]
public static class UnsafeUtility
{
	private struct HashCode64`1
	{
		public static readonly long Value; //Field offset: 0x0

		private static HashCode64`1() { }

	}

	internal struct TypeFlagsCache`1
	{
		internal static readonly int flags; //Field offset: 0x0

		private static TypeFlagsCache`1() { }

		[BurstDiscard]
		private static void Init(ref int flags) { }

	}


	internal static T Add(ref T source, int elementOffset) { }

	public static void* AddressOf(ref T output) { }

	public static int AlignOf() { }

	public static T ArrayElementAsRef(void* ptr, int index) { }

	internal static T As(object from) { }

	public static T As(ref U from) { }

	public static T AsRef(void* ptr) { }

	public static void CopyPtrToStructure(void* ptr, out T output) { }

	public static void CopyStructureToPtr(ref T input, void* ptr) { }

	public static bool EnumEquals(T lhs, T rhs) { }

	public static int EnumToInt(T enumValue) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void Free(void* memory, Allocator allocator) { }

	public static void Free(void* memory, MemoryLabel label) { }

	public static void FreeTracked(void* memory, MemoryLabel label) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void FreeTracked(void* memory, Allocator allocator) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ImageConversionModule"})]
	internal static Span<byte> GetByteSpanFromArray(Array array, int arraySize, int elementSize) { }

	internal static Span<byte> GetByteSpanFromList(List<T> list) { }

	public static int GetFieldOffset(FieldInfo field) { }

	[NativeMethod(IsThreadSafe = True)]
	private static int GetFieldOffsetInClass(FieldInfo field) { }

	[NativeMethod(IsThreadSafe = True)]
	private static int GetFieldOffsetInStruct(FieldInfo field) { }

	internal static string GetReasonForArrayNonBlittable(Array arr) { }

	internal static string GetReasonForGenericListNonBlittable() { }

	private static string GetReasonForTypeNonBlittableImpl(Type t, string name) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static int GetScriptingTypeFlags(Type type) { }

	private static void InternalCopyPtrToStructure(void* ptr, out T output) { }

	private static void InternalCopyStructureToPtr(ref T input, void* ptr) { }

	private static void InternalEnumToInt(ref T enumValue, ref int intValue) { }

	internal static bool IsArrayBlittable(Array arr) { }

	public static bool IsBlittable() { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool IsBlittable(Type type) { }

	private static bool IsBlittableValueType(Type t) { }

	internal static bool IsGenericListBlittable() { }

	public static bool IsUnmanaged() { }

	[BurstAuthorizedExternalMethod]
	[NativeMethod(IsThreadSafe = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakErase(nint handle, LeakCategory category) { }

	[BurstAuthorizedExternalMethod]
	[NativeMethod(IsThreadSafe = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakRecord(nint handle, LeakCategory category, int callstacksToSkip) { }

	public static void* Malloc(long size, int alignment, Allocator allocator) { }

	public static void* Malloc(long size, int alignment, MemoryLabel label) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	private static void* Malloc(long size, int alignment, Allocator allocator, nint label) { }

	public static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	internal static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip, nint label) { }

	public static void* MallocTracked(long size, int alignment, MemoryLabel label, int callstacksToSkip) { }

	public static void MemClear(void* destination, long size) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static int MemCmp(void* ptr1, void* ptr2, long size) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void MemCpy(void* destination, void* source, long size) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void MemCpyReplicate(void* destination, void* source, int size, int count) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void MemCpyStride(void* destination, int destinationStride, void* source, int sourceStride, int elementSize, int count) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void MemMove(void* destination, void* source, long size) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public static void MemSet(void* destination, byte value, long size) { }

	public static T ReadArrayElement(void* source, int index) { }

	public static T ReadArrayElementWithStride(void* source, int index, int stride) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int SizeOf(Type type) { }

	public static int SizeOf() { }

	public static void WriteArrayElement(void* destination, int index, T value) { }

	public static void WriteArrayElementWithStride(void* destination, int index, int stride, T value) { }

}

