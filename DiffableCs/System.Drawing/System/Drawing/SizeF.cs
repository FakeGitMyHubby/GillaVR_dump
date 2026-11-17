namespace System.Drawing;

public struct SizeF : IEquatable<T>
{
	private float width; //Field offset: 0x0
	private float height; //Field offset: 0x4

	public float Height
	{
		 get { } //Length: 8
	}

	public float Width
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(SizeF other) { }

	public float get_Height() { }

	public float get_Width() { }

	public override int GetHashCode() { }

	public static bool op_Equality(SizeF sz1, SizeF sz2) { }

	public override string ToString() { }

}

