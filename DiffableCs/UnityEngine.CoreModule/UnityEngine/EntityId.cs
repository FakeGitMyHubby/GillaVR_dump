namespace UnityEngine;

public struct EntityId : T, JobWrapper<T>, T
{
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

	public ulong GetRawData() { }

	public static bool op_Equality(EntityId left, EntityId right) { }

	public static int op_Implicit(EntityId entityId) { }

	public static EntityId op_Implicit(int intValue) { }

	public static bool op_Inequality(EntityId left, EntityId right) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public static ulong ToULong(EntityId entityId) { }

}

