namespace System.ComponentModel;

public sealed class ImmutableObjectAttribute : Attribute
{
	public static readonly ImmutableObjectAttribute Yes; //Field offset: 0x0
	public static readonly ImmutableObjectAttribute No; //Field offset: 0x8
	public static readonly ImmutableObjectAttribute Default; //Field offset: 0x10
	private readonly bool <Immutable>k__BackingField; //Field offset: 0x10

	public bool Immutable
	{
		 get { } //Length: 8
	}

	private static ImmutableObjectAttribute() { }

	public ImmutableObjectAttribute(bool immutable) { }

	public override bool Equals(object obj) { }

	public bool get_Immutable() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

