namespace Photon.Voice;

public struct Flip
{
	public static Flip None; //Field offset: 0x0
	public static Flip Vertical; //Field offset: 0x2
	public static Flip Horizontal; //Field offset: 0x4
	public static Flip Both; //Field offset: 0x6
	private bool <IsVertical>k__BackingField; //Field offset: 0x0
	private bool <IsHorizontal>k__BackingField; //Field offset: 0x1

	public bool IsHorizontal
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsVertical
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static Flip() { }

	public override bool Equals(object obj) { }

	public bool get_IsHorizontal() { }

	public bool get_IsVertical() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Flip f1, Flip f2) { }

	public static bool op_Inequality(Flip f1, Flip f2) { }

	public static Flip op_Multiply(Flip f1, Flip f2) { }

	private void set_IsHorizontal(bool value) { }

	private void set_IsVertical(bool value) { }

}

