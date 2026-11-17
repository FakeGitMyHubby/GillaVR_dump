namespace System.ComponentModel;

[AttributeUsage(1028, AllowMultiple = True, Inherited = True)]
[Conditional("FALSE")]
public sealed class DesignerAttribute : Attribute
{
	private readonly string designerTypeName; //Field offset: 0x10
	private readonly string designerBaseTypeName; //Field offset: 0x18
	private string typeId; //Field offset: 0x20

	public string DesignerBaseTypeName
	{
		 get { } //Length: 8
	}

	public string DesignerTypeName
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 156
	}

	public DesignerAttribute(string designerTypeName) { }

	public DesignerAttribute(Type designerType) { }

	public DesignerAttribute(string designerTypeName, string designerBaseTypeName) { }

	public DesignerAttribute(string designerTypeName, Type designerBaseType) { }

	public DesignerAttribute(Type designerType, Type designerBaseType) { }

	public override bool Equals(object obj) { }

	public string get_DesignerBaseTypeName() { }

	public string get_DesignerTypeName() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

}

