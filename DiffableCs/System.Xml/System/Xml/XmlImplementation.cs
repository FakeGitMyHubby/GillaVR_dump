namespace System.Xml;

public class XmlImplementation
{
	private XmlNameTable nameTable; //Field offset: 0x10

	internal XmlNameTable NameTable
	{
		 get { } //Length: 8
	}

	public XmlImplementation() { }

	public XmlImplementation(XmlNameTable nt) { }

	public virtual XmlDocument CreateDocument() { }

	internal XmlNameTable get_NameTable() { }

}

