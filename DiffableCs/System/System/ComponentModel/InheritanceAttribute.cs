namespace System.ComponentModel;

public sealed class InheritanceAttribute : Attribute
{
	public static readonly InheritanceAttribute Inherited; //Field offset: 0x0
	public static readonly InheritanceAttribute InheritedReadOnly; //Field offset: 0x8
	public static readonly InheritanceAttribute NotInherited; //Field offset: 0x10
	public static readonly InheritanceAttribute Default; //Field offset: 0x18
	private readonly InheritanceLevel <InheritanceLevel>k__BackingField; //Field offset: 0x10

	public InheritanceLevel InheritanceLevel
	{
		 get { } //Length: 8
	}

	private static InheritanceAttribute() { }

	public InheritanceAttribute() { }

	public InheritanceAttribute(InheritanceLevel inheritanceLevel) { }

	public override bool Equals(object value) { }

	public InheritanceLevel get_InheritanceLevel() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	public override string ToString() { }

}

