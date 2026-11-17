namespace System.Runtime.InteropServices;

public static class Marshal
{
	internal class MarshalerInstanceKeyComparer : T
	{

		public MarshalerInstanceKeyComparer() { }

		public bool Equals(ValueTuple<Type, string> lhs, ValueTuple<Type, string> rhs) { }

		public int GetHashCode(ValueTuple<Type, string> key) { }

	}

	internal delegate SecureStringAllocator
	{

		public SecureStringAllocator(object object, nint method) { }

		public virtual nint Invoke(int len) { }

	}

	internal sealed class TopLevelAssemblyTypeResolver
	{
		private Assembly m_topLevelAssembly; //Field offset: 0x10

		public TopLevelAssemblyTypeResolver(Assembly topLevelAssembly) { }

		public Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase) { }

	}

	public static readonly int SystemMaxDBCSCharSize; //Field offset: 0x0
	public static readonly int SystemDefaultCharSize; //Field offset: 0x4
	internal static Dictionary<ValueTuple<Type, string>, ICustomMarshaler> MarshalerInstanceCache; //Field offset: 0x8
	internal static readonly object MarshalerInstanceCacheLock; //Field offset: 0x10

	private static Marshal() { }

	[ReliabilityContract(3, 1)]
	public static nint AllocHGlobal(nint cb) { }

	[ReliabilityContract(3, 1)]
	public static nint AllocHGlobal(int cb) { }

	private static void ClearAnsi(nint ptr) { }

	private static void ClearUnicode(nint ptr) { }

	public static void Copy(nint source, short[] destination, int startIndex, int length) { }

	public static void Copy(byte[] source, int startIndex, nint destination, int length) { }

	public static void Copy(nint source, byte[] destination, int startIndex, int length) { }

	public static void Copy(nint source, char[] destination, int startIndex, int length) { }

	public static void Copy(nint source, float[] destination, int startIndex, int length) { }

	internal static void copy_from_unmanaged(nint source, int startIndex, Array destination, int length) { }

	private static void copy_from_unmanaged_fixed(nint source, int startIndex, Array destination, int length, void* fixed_destination_element) { }

	internal static void copy_to_unmanaged(byte[] source, int startIndex, nint destination, int length) { }

	private static void copy_to_unmanaged_fixed(Array source, int startIndex, nint destination, int length, void* fixed_source_element) { }

	public static void FreeBSTR(nint ptr) { }

	[ReliabilityContract(3, 2)]
	public static void FreeHGlobal(nint hglobal) { }

	internal static ICustomMarshaler GetCustomMarshalerInstance(Type type, string cookie) { }

	public static Delegate GetDelegateForFunctionPointer(nint ptr, Type t) { }

	public static TDelegate GetDelegateForFunctionPointer(nint ptr) { }

	private static Delegate GetDelegateForFunctionPointerInternal(nint ptr, Type t) { }

	public static nint GetFunctionPointerForDelegate(Delegate d) { }

	public static nint GetFunctionPointerForDelegate(TDelegate d) { }

	private static nint GetFunctionPointerForDelegateInternal(Delegate d) { }

	public static int GetHRForException(Exception e) { }

	[ReliabilityContract(3, 2)]
	public static int GetLastWin32Error() { }

	public static bool IsComObject(object o) { }

	public static nint OffsetOf(Type t, string fieldName) { }

	public static string PtrToStringAnsi(nint ptr) { }

	public static string PtrToStringUni(nint ptr) { }

	public static string PtrToStringUni(nint ptr, int len) { }

	[ComVisible(True)]
	public static object PtrToStructure(nint ptr, Type structureType) { }

	public static T PtrToStructure(nint ptr) { }

	public static byte ReadByte(nint ptr) { }

	public static byte ReadByte(nint ptr, int ofs) { }

	public static short ReadInt16(nint ptr, int ofs) { }

	[ReliabilityContract(3, 2)]
	public static int ReadInt32(nint ptr) { }

	internal static nint SecureStringGlobalAllocator(int len) { }

	public static nint SecureStringToGlobalAllocUnicode(SecureString s) { }

	internal static nint SecureStringToUnicode(SecureString s, SecureStringAllocator allocator) { }

	internal static void SetLastWin32Error(int error) { }

	public static int SizeOf(Type t) { }

	public static int SizeOf() { }

	public static int SizeOf(T structure) { }

	private static bool skip_fixed(Array array, int startIndex) { }

	private static nint StringToHGlobalAnsi(char* s, int length) { }

	public static nint StringToHGlobalAnsi(string s) { }

	public static void StructureToPtr(T structure, nint ptr, bool fDeleteOld) { }

	[ComVisible(True)]
	[ReliabilityContract(3, 1)]
	public static void StructureToPtr(object structure, nint ptr, bool fDeleteOld) { }

	public static nint UnsafeAddrOfPinnedArrayElement(T[] arr, int index) { }

	public static nint UnsafeAddrOfPinnedArrayElement(Array arr, int index) { }

	public static void WriteByte(nint ptr, int ofs, byte val) { }

	public static void WriteByte(nint ptr, byte val) { }

	public static void WriteInt16(nint ptr, int ofs, short val) { }

	public static void WriteInt32(nint ptr, int ofs, int val) { }

	public static void WriteInt32(nint ptr, int val) { }

	public static void WriteInt64(nint ptr, int ofs, long val) { }

	public static void WriteIntPtr(nint ptr, int ofs, nint val) { }

	public static void ZeroFreeGlobalAllocAnsi(nint s) { }

	public static void ZeroFreeGlobalAllocUnicode(nint s) { }

}

