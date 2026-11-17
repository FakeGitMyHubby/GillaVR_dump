namespace System.Runtime.InteropServices;

[ComVisible(True)]
public struct GCHandle
{
	private nint handle; //Field offset: 0x0

	public bool IsAllocated
	{
		 get { } //Length: 16
	}

	public object Target
	{
		 get { } //Length: 116
		 set { } //Length: 88
	}

	private GCHandle(nint h) { }

	private GCHandle(object obj) { }

	internal GCHandle(object value, GCHandleType type) { }

	public nint AddrOfPinnedObject() { }

	public static GCHandle Alloc(object value, GCHandleType type) { }

	public static GCHandle Alloc(object value) { }

	internal static bool CanDereferenceHandle(nint handle) { }

	private static bool CheckCurrentDomain(nint handle) { }

	public override bool Equals(object o) { }

	public void Free() { }

	private static void FreeHandle(nint handle) { }

	public static GCHandle FromIntPtr(nint value) { }

	public bool get_IsAllocated() { }

	public object get_Target() { }

	private static nint GetAddrOfPinnedObject(nint handle) { }

	public override int GetHashCode() { }

	internal static object GetRef(nint handle) { }

	private static object GetTarget(nint handle) { }

	private static nint GetTargetHandle(object obj, nint handle, GCHandleType type) { }

	public static bool op_Equality(GCHandle a, GCHandle b) { }

	public static nint op_Explicit(GCHandle value) { }

	public static GCHandle op_Explicit(nint value) { }

	public void set_Target(object value) { }

	internal static void SetRef(nint handle, object value) { }

	public static nint ToIntPtr(GCHandle value) { }

}

