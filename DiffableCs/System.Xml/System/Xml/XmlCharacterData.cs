namespace System.Xml;

public abstract class XmlCharacterData : XmlLinkedNode
{
	private string data; //Field offset: 0x20

	public virtual string Data
	{
		 get { } //Length: 36
		 set { } //Length: 196
	}

	public override string InnerText
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public override string Value
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	protected internal XmlCharacterData(string data, XmlDocument doc) { }

	internal bool CheckOnData(string data) { }

	internal bool DecideXPNodeTypeForTextNodes(XmlNode node, ref XPathNodeType xnt) { }

	public virtual string get_Data() { }

	public override string get_InnerText() { }

	public override string get_Value() { }

	public virtual void set_Data(string value) { }

	public override void set_InnerText(string value) { }

	public override void set_Value(string value) { }

}

