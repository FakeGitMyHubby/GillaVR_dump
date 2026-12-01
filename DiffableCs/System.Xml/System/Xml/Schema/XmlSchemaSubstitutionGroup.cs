namespace System.Xml.Schema;

internal class XmlSchemaSubstitutionGroup : XmlSchemaObject
{
	private ArrayList membersList; //Field offset: 0x38
	private XmlQualifiedName examplar; //Field offset: 0x40

	internal XmlQualifiedName Examplar
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ArrayList Members
	{
		 get { } //Length: 8
	}

	public XmlSchemaSubstitutionGroup() { }

	internal XmlQualifiedName get_Examplar() { }

	internal ArrayList get_Members() { }

	internal void set_Examplar(XmlQualifiedName value) { }

}

