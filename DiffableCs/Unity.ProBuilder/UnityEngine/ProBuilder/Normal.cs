namespace UnityEngine.ProBuilder;

public struct Normal : T
{
	private Vector3 <normal>k__BackingField; //Field offset: 0x0
	private Vector4 <tangent>k__BackingField; //Field offset: 0xC
	private Vector3 <bitangent>k__BackingField; //Field offset: 0x1C

	public Vector3 bitangent
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector3 normal
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector4 tangent
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public override bool Equals(object obj) { }

	public bool Equals(Normal other) { }

	public Vector3 get_bitangent() { }

	public Vector3 get_normal() { }

	public Vector4 get_tangent() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Normal a, Normal b) { }

	public static bool op_Inequality(Normal a, Normal b) { }

	public void set_bitangent(Vector3 value) { }

	public void set_normal(Vector3 value) { }

	public void set_tangent(Vector4 value) { }

}

