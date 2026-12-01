namespace System.ComponentModel.Design.Serialization;

public sealed class RootDesignerSerializerAttribute : Attribute
{
	private string _typeId; //Field offset: 0x10
	private readonly bool <Reloadable>k__BackingField; //Field offset: 0x18
	private readonly string <SerializerTypeName>k__BackingField; //Field offset: 0x20
	private readonly string <SerializerBaseTypeName>k__BackingField; //Field offset: 0x28

	public string SerializerBaseTypeName
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 156
	}

	public RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable) { }

	public string get_SerializerBaseTypeName() { }

	public override object get_TypeId() { }

}

