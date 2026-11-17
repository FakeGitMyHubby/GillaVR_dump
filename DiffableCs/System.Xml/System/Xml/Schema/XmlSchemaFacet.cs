namespace System.Xml.Schema;

public abstract class XmlSchemaFacet : XmlSchemaAnnotated
{
	private string value; //Field offset: 0x50
	private bool isFixed; //Field offset: 0x58
	private FacetType facetType; //Field offset: 0x5C

	internal FacetType FacetType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DefaultValue(False)]
	[XmlAttribute("fixed")]
	public virtual bool IsFixed
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	[XmlAttribute("value")]
	public string Value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected XmlSchemaFacet() { }

	internal FacetType get_FacetType() { }

	public virtual bool get_IsFixed() { }

	public string get_Value() { }

	internal void set_FacetType(FacetType value) { }

	public virtual void set_IsFixed(bool value) { }

	public void set_Value(string value) { }

}

