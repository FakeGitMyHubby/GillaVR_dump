namespace System.Xml.Serialization;

[AttributeUsage(256)]
public class XmlEnumAttribute : Attribute
{
	private string name; //Field offset: 0x10

	public string Name
	{
		 get { } //Length: 8
	}

	public XmlEnumAttribute(string name) { }

	internal void AddKeyHash(StringBuilder sb) { }

	public string get_Name() { }

}

