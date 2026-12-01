namespace System.Drawing;

public struct Size : PlayFabRequestEvent<ListContainerImagesRequest>
{
	private int width; //Field offset: 0x0
	private int height; //Field offset: 0x4

	public int Height
	{
		 get { } //Length: 8
	}

	public int Width
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Size other) { }

	public int get_Height() { }

	public int get_Width() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Size sz1, Size sz2) { }

	public override string ToString() { }

}

