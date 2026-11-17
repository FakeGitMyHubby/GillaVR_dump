namespace UnityEngine;

[UsedByNativeCode]
public struct PropertyName : T
{
	internal int id; //Field offset: 0x0

	public PropertyName(string name) { }

	public PropertyName(PropertyName other) { }

	public override bool Equals(object other) { }

	public bool Equals(PropertyName other) { }

	public override int GetHashCode() { }

	public static bool IsNullOrEmpty(PropertyName prop) { }

	public static bool op_Equality(PropertyName lhs, PropertyName rhs) { }

	public static PropertyName op_Implicit(string name) { }

	public override string ToString() { }

}

