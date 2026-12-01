namespace System.ComponentModel;

public sealed class DesignerCategoryAttribute : Attribute
{
	public static readonly DesignerCategoryAttribute Component; //Field offset: 0x0
	public static readonly DesignerCategoryAttribute Default; //Field offset: 0x8
	public static readonly DesignerCategoryAttribute Form; //Field offset: 0x10
	public static readonly DesignerCategoryAttribute Generic; //Field offset: 0x18
	private readonly string <Category>k__BackingField; //Field offset: 0x10

	public string Category
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 52
	}

	private static DesignerCategoryAttribute() { }

	public DesignerCategoryAttribute() { }

	public DesignerCategoryAttribute(string category) { }

	public override bool Equals(object obj) { }

	public string get_Category() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

