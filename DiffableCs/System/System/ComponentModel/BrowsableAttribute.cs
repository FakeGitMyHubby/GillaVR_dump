namespace System.ComponentModel;

public sealed class BrowsableAttribute : Attribute
{
	public static readonly BrowsableAttribute Yes; //Field offset: 0x0
	public static readonly BrowsableAttribute No; //Field offset: 0x8
	public static readonly BrowsableAttribute Default; //Field offset: 0x10
	private readonly bool <Browsable>k__BackingField; //Field offset: 0x10

	public bool Browsable
	{
		 get { } //Length: 8
	}

	private static BrowsableAttribute() { }

	public BrowsableAttribute(bool browsable) { }

	public override bool Equals(object obj) { }

	public bool get_Browsable() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

