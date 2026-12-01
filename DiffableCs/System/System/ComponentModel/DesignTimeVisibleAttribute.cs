namespace System.ComponentModel;

public sealed class DesignTimeVisibleAttribute : Attribute
{
	public static readonly DesignTimeVisibleAttribute Yes; //Field offset: 0x0
	public static readonly DesignTimeVisibleAttribute No; //Field offset: 0x8
	public static readonly DesignTimeVisibleAttribute Default; //Field offset: 0x10
	private readonly bool <Visible>k__BackingField; //Field offset: 0x10

	public bool Visible
	{
		 get { } //Length: 8
	}

	private static DesignTimeVisibleAttribute() { }

	public DesignTimeVisibleAttribute(bool visible) { }

	public DesignTimeVisibleAttribute() { }

	public override bool Equals(object obj) { }

	public bool get_Visible() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

