namespace System.Drawing;

public struct PointF : IEquatable<T>
{
	private float x; //Field offset: 0x0
	private float y; //Field offset: 0x4

	public float X
	{
		 get { } //Length: 8
	}

	public float Y
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(PointF other) { }

	public float get_X() { }

	public float get_Y() { }

	public override int GetHashCode() { }

	public static bool op_Equality(PointF left, PointF right) { }

	public override string ToString() { }

}

