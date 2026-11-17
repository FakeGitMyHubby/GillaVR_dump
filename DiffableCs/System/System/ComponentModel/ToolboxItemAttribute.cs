namespace System.ComponentModel;

[AttributeUsage(32767)]
public class ToolboxItemAttribute : Attribute
{
	public static readonly ToolboxItemAttribute Default; //Field offset: 0x0
	public static readonly ToolboxItemAttribute None; //Field offset: 0x8
	private Type _toolboxItemType; //Field offset: 0x10
	private string _toolboxItemTypeName; //Field offset: 0x18

	public Type ToolboxItemType
	{
		 get { } //Length: 392
	}

	public string ToolboxItemTypeName
	{
		 get { } //Length: 36
	}

	private static ToolboxItemAttribute() { }

	public ToolboxItemAttribute(bool defaultType) { }

	public ToolboxItemAttribute(string toolboxItemTypeName) { }

	public ToolboxItemAttribute(Type toolboxItemType) { }

	public override bool Equals(object obj) { }

	public Type get_ToolboxItemType() { }

	public string get_ToolboxItemTypeName() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

