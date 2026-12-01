namespace System.ComponentModel;

public sealed class DesignerSerializationVisibilityAttribute : Attribute
{
	public static readonly DesignerSerializationVisibilityAttribute Content; //Field offset: 0x0
	public static readonly DesignerSerializationVisibilityAttribute Hidden; //Field offset: 0x8
	public static readonly DesignerSerializationVisibilityAttribute Visible; //Field offset: 0x10
	public static readonly DesignerSerializationVisibilityAttribute Default; //Field offset: 0x18
	private readonly DesignerSerializationVisibility <Visibility>k__BackingField; //Field offset: 0x10

	public DesignerSerializationVisibility Visibility
	{
		 get { } //Length: 8
	}

	private static DesignerSerializationVisibilityAttribute() { }

	public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility) { }

	public override bool Equals(object obj) { }

	public DesignerSerializationVisibility get_Visibility() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

