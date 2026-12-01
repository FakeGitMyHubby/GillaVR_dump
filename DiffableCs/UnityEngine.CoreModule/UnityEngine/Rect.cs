namespace UnityEngine;

public struct Rect : T, JaggedSpan<float3>
{
	private static readonly Rect kZero; //Field offset: 0x0
	private float m_XMin; //Field offset: 0x0
	private float m_YMin; //Field offset: 0x4
	private float m_Width; //Field offset: 0x8
	private float m_Height; //Field offset: 0xC

	public Vector2 center
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public float height
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 max
	{
		 get { } //Length: 16
		 set { } //Length: 120
	}

	public Vector2 min
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public Vector2 position
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 size
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float width
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float x
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float xMax
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public float xMin
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public float y
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float yMax
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public float yMin
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public static Rect zero
	{
		 get { } //Length: 92
	}

	private static Rect() { }

	public Rect(Rect source) { }

	public Rect(float x, float y, float width, float height) { }

	public Rect(Vector2 position, Vector2 size) { }

	public bool Contains(Vector3 point) { }

	public bool Contains(Vector2 point) { }

	public override bool Equals(object other) { }

	public bool Equals(in Rect other) { }

	public bool Equals(Rect other) { }

	public Vector2 get_center() { }

	public float get_height() { }

	public Vector2 get_max() { }

	public Vector2 get_min() { }

	public Vector2 get_position() { }

	public Vector2 get_size() { }

	public float get_width() { }

	public float get_x() { }

	public float get_xMax() { }

	public float get_xMin() { }

	public float get_y() { }

	public float get_yMax() { }

	public float get_yMin() { }

	public static Rect get_zero() { }

	public override int GetHashCode() { }

	public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { }

	public static bool op_Equality(Rect lhs, Rect rhs) { }

	public static bool op_Inequality(Rect lhs, Rect rhs) { }

	public bool Overlaps(Rect other) { }

	public bool Overlaps(Rect other, bool allowInverse) { }

	public bool Overlaps(in Rect other) { }

	public void set_center(Vector2 value) { }

	public void set_height(float value) { }

	public void set_max(Vector2 value) { }

	public void set_min(Vector2 value) { }

	public void set_position(Vector2 value) { }

	public void set_size(Vector2 value) { }

	public void set_width(float value) { }

	public void set_x(float value) { }

	public void set_xMax(float value) { }

	public void set_xMin(float value) { }

	public void set_y(float value) { }

	public void set_yMax(float value) { }

	public void set_yMin(float value) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public override string ToString() { }

	private static bool UnorderedOverlaps(in Rect lhs, in Rect rhs) { }

}

