namespace System.Drawing;

public struct Point : PlayFabRequestEvent<ListCertificateSummariesRequest>
{
	private int x; //Field offset: 0x0
	private int y; //Field offset: 0x4

	public int X
	{
		 get { } //Length: 8
	}

	public int Y
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Point other) { }

	public int get_X() { }

	public int get_Y() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Point left, Point right) { }

	public override string ToString() { }

}

