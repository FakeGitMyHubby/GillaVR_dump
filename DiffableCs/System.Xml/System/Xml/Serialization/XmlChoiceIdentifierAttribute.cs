namespace System.Xml.Serialization;

public class XmlChoiceIdentifierAttribute : Attribute
{
	private string memberName; //Field offset: 0x10

	public string MemberName
	{
		 get { } //Length: 36
	}

	internal void AddKeyHash(StringBuilder sb) { }

	public string get_MemberName() { }

}

