namespace System.ComponentModel;

public sealed class MergablePropertyAttribute : Attribute
{
	public static readonly MergablePropertyAttribute Yes; //Field offset: 0x0
	public static readonly MergablePropertyAttribute No; //Field offset: 0x8
	public static readonly MergablePropertyAttribute Default; //Field offset: 0x10
	private readonly bool <AllowMerge>k__BackingField; //Field offset: 0x10

	public bool AllowMerge
	{
		 get { } //Length: 8
	}

	private static MergablePropertyAttribute() { }

	public MergablePropertyAttribute(bool allowMerge) { }

	public override bool Equals(object obj) { }

	public bool get_AllowMerge() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

