namespace System.ComponentModel;

public class AttributeProviderAttribute : Attribute
{
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18

	public string PropertyName
	{
		 get { } //Length: 8
	}

	public string TypeName
	{
		 get { } //Length: 8
	}

	public AttributeProviderAttribute(string typeName) { }

	public AttributeProviderAttribute(string typeName, string propertyName) { }

	public AttributeProviderAttribute(Type type) { }

	public string get_PropertyName() { }

	public string get_TypeName() { }

}

