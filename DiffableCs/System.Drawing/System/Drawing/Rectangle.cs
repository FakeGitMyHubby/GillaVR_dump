namespace System.Drawing;

public struct Rectangle : PlayFabRequestEvent<ListContainerImageTagsRequest>
{
	private int x; //Field offset: 0x0
	private int y; //Field offset: 0x4
	private int width; //Field offset: 0x8
	private int height; //Field offset: 0xC

	public int Height
	{
		 get { } //Length: 8
	}

	public int Width
	{
		 get { } //Length: 8
	}

	public int X
	{
		 get { } //Length: 8
	}

	public int Y
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Rectangle other) { }

	public int get_Height() { }

	public int get_Width() { }

	public int get_X() { }

	public int get_Y() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Rectangle left, Rectangle right) { }

	public override string ToString() { }

}

