namespace UnityEngine;

public struct RectInt : T, JaggedSpan<float4x4>
{
	private static readonly RectInt kZero; //Field offset: 0x0
	private int m_XMin; //Field offset: 0x0
	private int m_YMin; //Field offset: 0x4
	private int m_Width; //Field offset: 0x8
	private int m_Height; //Field offset: 0xC

	public Vector2 center
	{
		 get { } //Length: 32
	}

	public int height
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2Int position
	{
		 get { } //Length: 8
	}

	public int width
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int x
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int xMax
	{
		 get { } //Length: 24
	}

	public int xMin
	{
		 get { } //Length: 24
	}

	public int y
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int yMax
	{
		 get { } //Length: 24
	}

	public int yMin
	{
		 get { } //Length: 24
	}

	public static RectInt zero
	{
		 get { } //Length: 88
	}

	private static RectInt() { }

	public RectInt(int xMin, int yMin, int width, int height) { }

	public bool Contains(Vector2Int position) { }

	public bool Equals(RectInt other) { }

	public override bool Equals(object other) { }

	public bool Equals(in RectInt other) { }

	public Vector2 get_center() { }

	public int get_height() { }

	public Vector2Int get_position() { }

	public int get_width() { }

	public int get_x() { }

	public int get_xMax() { }

	public int get_xMin() { }

	public int get_y() { }

	public int get_yMax() { }

	public int get_yMin() { }

	public static RectInt get_zero() { }

	public override int GetHashCode() { }

	public static bool op_Inequality(RectInt lhs, RectInt rhs) { }

	public bool Overlaps(RectInt other) { }

	public void set_height(int value) { }

	public void set_width(int value) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

