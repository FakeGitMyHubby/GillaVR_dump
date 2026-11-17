namespace UnityEngine;

[MovedFrom(True, "UnityEditor", "UnityEditor", null)]
[NativeHeader("Runtime/Utilities/GUID.h")]
[RequiredByNativeCode]
public struct GUID : T, AlignOfHelper<EmbeddedArray32<EntityId>>, T
{
	private uint m_Value0; //Field offset: 0x0
	private uint m_Value1; //Field offset: 0x4
	private uint m_Value2; //Field offset: 0x8
	private uint m_Value3; //Field offset: 0xC

	public int CompareTo(object obj) { }

	public int CompareTo(GUID rhs) { }

	public override bool Equals(object obj) { }

	public bool Equals(GUID obj) { }

	public override int GetHashCode() { }

	[NativeMethod(Name = "GUIDToString", IsFreeFunction = True, IsThreadSafe = True)]
	private static string GUIDToHexInternal(ref GUID value) { }

	private static void GUIDToHexInternal_Injected(ref GUID value, out ManagedSpanWrapper ret) { }

	public static bool op_Equality(GUID x, GUID y) { }

	public static bool op_GreaterThan(GUID x, GUID y) { }

	public static bool op_LessThan(GUID x, GUID y) { }

	public override string ToString() { }

}

