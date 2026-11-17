namespace UnityEngine;

[UsedByNativeCode]
public struct RectInt : Action<UIMode, bool>, T
{
	private static readonly RectInt kZero; //Field offset: 0x0
	[SerializeField]
	private int m_XMin; //Field offset: 0x0
	[SerializeField]
	private int m_YMin; //Field offset: 0x4
	[SerializeField]
	private int m_Width; //Field offset: 0x8
	[SerializeField]
	private int m_Height; //Field offset: 0xC

	public Vector2 center
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public int height
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2Int position
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int width
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int x
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int xMax
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public int xMin
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public int y
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int yMax
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public int yMin
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public static RectInt zero
	{
		 get { } //Length: 88
	}

	private static RectInt() { }

	public RectInt(int xMin, int yMin, int width, int height) { }

	[IsReadOnly]
	public bool Contains(Vector2Int position) { }

	[IsReadOnly]
	public bool Equals(RectInt other) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	[IsReadOnly]
	public bool Equals(in RectInt other) { }

	[IsReadOnly]
	public Vector2 get_center() { }

	[IsReadOnly]
	public int get_height() { }

	[IsReadOnly]
	public Vector2Int get_position() { }

	[IsReadOnly]
	public int get_width() { }

	[IsReadOnly]
	public int get_x() { }

	[IsReadOnly]
	public int get_xMax() { }

	[IsReadOnly]
	public int get_xMin() { }

	[IsReadOnly]
	public int get_y() { }

	[IsReadOnly]
	public int get_yMax() { }

	[IsReadOnly]
	public int get_yMin() { }

	public static RectInt get_zero() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Inequality(RectInt lhs, RectInt rhs) { }

	[IsReadOnly]
	public bool Overlaps(RectInt other) { }

	public void set_height(int value) { }

	public void set_width(int value) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

