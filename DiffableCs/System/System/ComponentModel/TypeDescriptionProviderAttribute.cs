namespace System.ComponentModel;

public sealed class TypeDescriptionProviderAttribute : Attribute
{
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10

	public string TypeName
	{
		 get { } //Length: 8
	}

	public TypeDescriptionProviderAttribute(string typeName) { }

	public TypeDescriptionProviderAttribute(Type type) { }

	public string get_TypeName() { }

}

