namespace UnityEngine;

public struct Plane : JaggedSpan<ulong>, T
{
	private Vector3 m_Normal; //Field offset: 0x0
	private float m_Distance; //Field offset: 0xC

	public float distance
	{
		 get { } //Length: 8
	}

	public Vector3 normal
	{
		 get { } //Length: 12
	}

	public Plane(Vector3 inNormal, Vector3 inPoint) { }

	public Plane(Vector3 inNormal, float d) { }

	public Plane(Vector3 a, Vector3 b, Vector3 c) { }

	public override bool Equals(object other) { }

	public bool Equals(Plane other) { }

	public bool Equals(in Plane other) { }

	public float get_distance() { }

	public Vector3 get_normal() { }

	public float GetDistanceToPoint(Vector3 point) { }

	public override int GetHashCode() { }

	public static bool op_Equality(Plane lhs, Plane rhs) { }

	public bool Raycast(Ray ray, out float enter) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

