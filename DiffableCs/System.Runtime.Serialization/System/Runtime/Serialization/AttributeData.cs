namespace System.Runtime.Serialization;

internal class AttributeData
{
	public string prefix; //Field offset: 0x10
	public string ns; //Field offset: 0x18
	public string localName; //Field offset: 0x20
	public string value; //Field offset: 0x28

	public AttributeData() { }

}

