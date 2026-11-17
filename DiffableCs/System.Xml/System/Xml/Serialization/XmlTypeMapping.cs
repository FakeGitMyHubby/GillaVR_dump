namespace System.Xml.Serialization;

public class XmlTypeMapping : XmlMapping
{
	private string xmlType; //Field offset: 0x48
	private string xmlTypeNamespace; //Field offset: 0x50
	private TypeData type; //Field offset: 0x58
	private XmlTypeMapping baseMap; //Field offset: 0x60
	private bool multiReferenceType; //Field offset: 0x68
	private bool includeInSchema; //Field offset: 0x69
	private bool isNullable; //Field offset: 0x6A
	private bool isAny; //Field offset: 0x6B
	private ArrayList _derivedTypes; //Field offset: 0x70

	internal XmlTypeMapping BaseMap
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ArrayList DerivedTypes
	{
		 get { } //Length: 8
	}

	internal bool HasXmlTypeNamespace
	{
		 get { } //Length: 16
	}

	internal bool IncludeInSchema
	{
		 set { } //Length: 8
	}

	internal bool IsAny
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsNullable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool MultiReferenceType
	{
		 get { } //Length: 8
	}

	internal TypeData TypeData
	{
		 get { } //Length: 8
	}

	public string TypeFullName
	{
		 get { } //Length: 24
	}

	internal string XmlType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string XmlTypeNamespace
	{
		 get { } //Length: 36
		 set { } //Length: 8
	}

	internal XmlTypeMapping(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace) { }

	internal XmlTypeMapping get_BaseMap() { }

	internal ArrayList get_DerivedTypes() { }

	internal bool get_HasXmlTypeNamespace() { }

	internal bool get_IsAny() { }

	internal bool get_IsNullable() { }

	internal bool get_MultiReferenceType() { }

	internal TypeData get_TypeData() { }

	public string get_TypeFullName() { }

	internal string get_XmlType() { }

	internal string get_XmlTypeNamespace() { }

	internal XmlTypeMapping GetRealElementMap(string name, string ens) { }

	internal XmlTypeMapping GetRealTypeMap(Type objectType) { }

	internal void set_BaseMap(XmlTypeMapping value) { }

	internal void set_IncludeInSchema(bool value) { }

	internal void set_IsAny(bool value) { }

	internal void set_IsNullable(bool value) { }

	internal void set_XmlType(string value) { }

	internal void set_XmlTypeNamespace(string value) { }

	internal void UpdateRoot(XmlQualifiedName qname) { }

}

