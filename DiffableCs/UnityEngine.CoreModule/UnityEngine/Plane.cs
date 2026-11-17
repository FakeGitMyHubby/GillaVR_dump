namespace UnityEngine;

[UsedByNativeCode]
public struct Plane : T, Action<WebClient, UploadFileCompletedEventHandler>
{
	private Vector3 m_Normal; //Field offset: 0x0
	private float m_Distance; //Field offset: 0xC

	public float distance
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public Vector3 normal
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public Plane(Vector3 inNormal, Vector3 inPoint) { }

	public Plane(Vector3 inNormal, float d) { }

	public Plane(Vector3 a, Vector3 b, Vector3 c) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	[IsReadOnly]
	public bool Equals(Plane other) { }

	[IsReadOnly]
	public bool Equals(in Plane other) { }

	[IsReadOnly]
	public float get_distance() { }

	[IsReadOnly]
	public Vector3 get_normal() { }

	[IsReadOnly]
	public float GetDistanceToPoint(Vector3 point) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(Plane lhs, Plane rhs) { }

	[IsReadOnly]
	public bool Raycast(Ray ray, out float enter) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

