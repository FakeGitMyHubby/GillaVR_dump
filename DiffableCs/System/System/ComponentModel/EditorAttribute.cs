namespace System.ComponentModel;

public sealed class EditorAttribute : Attribute
{
	private string _typeId; //Field offset: 0x10
	private readonly string <EditorBaseTypeName>k__BackingField; //Field offset: 0x18
	private readonly string <EditorTypeName>k__BackingField; //Field offset: 0x20

	public string EditorBaseTypeName
	{
		 get { } //Length: 8
	}

	public string EditorTypeName
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 156
	}

	public EditorAttribute() { }

	public EditorAttribute(string typeName, string baseTypeName) { }

	public EditorAttribute(string typeName, Type baseType) { }

	public EditorAttribute(Type type, Type baseType) { }

	public override bool Equals(object obj) { }

	public string get_EditorBaseTypeName() { }

	public string get_EditorTypeName() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

}

