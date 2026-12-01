namespace System.ComponentModel;

public sealed class ProvidePropertyAttribute : Attribute
{
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x10
	private readonly string <ReceiverTypeName>k__BackingField; //Field offset: 0x18

	public string PropertyName
	{
		 get { } //Length: 8
	}

	public string ReceiverTypeName
	{
		 get { } //Length: 8
	}

	public override object TypeId
	{
		 get { } //Length: 52
	}

	public ProvidePropertyAttribute(string propertyName, Type receiverType) { }

	public ProvidePropertyAttribute(string propertyName, string receiverTypeName) { }

	public override bool Equals(object obj) { }

	public string get_PropertyName() { }

	public string get_ReceiverTypeName() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

}

