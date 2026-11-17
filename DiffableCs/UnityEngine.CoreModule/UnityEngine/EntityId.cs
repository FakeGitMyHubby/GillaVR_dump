namespace UnityEngine;

[NativeClass("EntityId")]
[NativeHeader("Runtime/BaseClasses/BaseObject.h")]
[UsedByNativeCode]
public struct EntityId : AlignOfHelper<UnsafeList<UnsafeList<float3>>>, T, AlignOfHelper<UnsafeList<AABB>>
{
	[SerializeField]
	private ulong m_rawData; //Field offset: 0x0

	public static EntityId None
	{
		 get { } //Length: 8
	}

	public int CompareTo(EntityId other) { }

	public override bool Equals(object obj) { }

	public bool Equals(EntityId other) { }

	public static EntityId FromULong(ulong input) { }

	public static EntityId get_None() { }

	public override int GetHashCode() { }

	[Obsolete("Please use EntityId.ToULong(EntityId) instead.", False)]
	public ulong GetRawData() { }

	public static bool op_Equality(EntityId left, EntityId right) { }

	[Obsolete("EntityId will not be representable by an int in the future. This casting operator will be removed in a future version.", True)]
	public static int op_Implicit(EntityId entityId) { }

	[Obsolete("EntityId will not be representable by an int in the future. This casting operator will be removed in a future version.", False)]
	public static EntityId op_Implicit(int intValue) { }

	public static bool op_Inequality(EntityId left, EntityId right) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public static ulong ToULong(EntityId entityId) { }

}

