namespace System.Xml;

public abstract class XmlLinkedNode : XmlNode
{
	internal XmlLinkedNode next; //Field offset: 0x18

	public override XmlNode NextSibling
	{
		 get { } //Length: 80
	}

	public override XmlNode PreviousSibling
	{
		 get { } //Length: 104
	}

	internal XmlLinkedNode(XmlDocument doc) { }

	public override XmlNode get_NextSibling() { }

	public override XmlNode get_PreviousSibling() { }

}

