namespace UnityEngine;

public struct Bounds : JaggedSpan<float>, T
{
	private Vector3 m_Center; //Field offset: 0x0
	private Vector3 m_Extents; //Field offset: 0xC

	public Vector3 center
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector3 extents
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector3 max
	{
		 get { } //Length: 32
		 set { } //Length: 80
	}

	public Vector3 min
	{
		 get { } //Length: 32
		 set { } //Length: 80
	}

	public Vector3 size
	{
		 get { } //Length: 24
		 set { } //Length: 32
	}

	public Bounds(Vector3 center, Vector3 size) { }

	public Vector3 ClosestPoint(Vector3 point) { }

	public bool Contains(Vector3 point) { }

	public void Encapsulate(Vector3 point) { }

	public void Encapsulate(Bounds bounds) { }

	public void Encapsulate(in Vector3 point) { }

	public override bool Equals(object other) { }

	public bool Equals(Bounds other) { }

	public bool Equals(in Bounds other) { }

	public void Expand(Vector3 amount) { }

	public void Expand(float amount) { }

	public Vector3 get_center() { }

	public Vector3 get_extents() { }

	public Vector3 get_max() { }

	public Vector3 get_min() { }

	public Vector3 get_size() { }

	public override int GetHashCode() { }

	private Vector3 Internal_ClosestPoint(in Vector3 point) { }

	private static void Internal_ClosestPoint_Injected(ref Bounds _unity_self, in Vector3 point, out Vector3 ret) { }

	private bool Internal_Contains(in Vector3 point) { }

	private float Internal_SqrDistance(in Vector3 point) { }

	public bool IntersectRay(Ray ray) { }

	private static bool IntersectRayAABB(in Ray ray, in Bounds bounds, out float dist) { }

	public bool Intersects(Bounds bounds) { }

	public static bool op_Inequality(Bounds lhs, Bounds rhs) { }

	public void set_center(Vector3 value) { }

	public void set_extents(Vector3 value) { }

	public void set_max(Vector3 value) { }

	public void set_min(Vector3 value) { }

	public void set_size(Vector3 value) { }

	public void SetMinMax(Vector3 min, Vector3 max) { }

	public void SetMinMax(in Vector3 min, in Vector3 max) { }

	public float SqrDistance(Vector3 point) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

