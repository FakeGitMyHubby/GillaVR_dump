namespace System.Xml.Schema;

internal sealed class SchemaEntity : INamedProperties<Translate>
{
	private XmlQualifiedName qname; //Field offset: 0x10
	private string url; //Field offset: 0x18
	private string pubid; //Field offset: 0x20
	private string text; //Field offset: 0x28
	private XmlQualifiedName ndata; //Field offset: 0x30
	private int lineNumber; //Field offset: 0x38
	private int linePosition; //Field offset: 0x3C
	private bool isParameter; //Field offset: 0x40
	private bool isExternal; //Field offset: 0x41
	private bool parsingInProgress; //Field offset: 0x42
	private bool isDeclaredInExternal; //Field offset: 0x43
	private string baseURI; //Field offset: 0x48
	private string declaredURI; //Field offset: 0x50

	internal string BaseURI
	{
		 get { } //Length: 36
		 set { } //Length: 8
	}

	internal bool DeclaredInExternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string DeclaredURI
	{
		 get { } //Length: 36
		 set { } //Length: 8
	}

	internal bool IsExternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int Line
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal XmlQualifiedName Name
	{
		 get { } //Length: 8
	}

	internal XmlQualifiedName NData
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool ParsingInProgress
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int Pos
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string Pubid
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private string System.Xml.IDtdEntityInfo.BaseUriString
	{
		 get { } //Length: 36
	}

	private string System.Xml.IDtdEntityInfo.DeclaredUriString
	{
		 get { } //Length: 36
	}

	private bool System.Xml.IDtdEntityInfo.IsDeclaredInExternal
	{
		 get { } //Length: 8
	}

	private bool System.Xml.IDtdEntityInfo.IsExternal
	{
		 get { } //Length: 8
	}

	private bool System.Xml.IDtdEntityInfo.IsParameterEntity
	{
		 get { } //Length: 8
	}

	private bool System.Xml.IDtdEntityInfo.IsUnparsedEntity
	{
		 get { } //Length: 40
	}

	private int System.Xml.IDtdEntityInfo.LineNumber
	{
		 get { } //Length: 8
	}

	private int System.Xml.IDtdEntityInfo.LinePosition
	{
		 get { } //Length: 8
	}

	private string System.Xml.IDtdEntityInfo.Name
	{
		 get { } //Length: 24
	}

	private string System.Xml.IDtdEntityInfo.PublicId
	{
		 get { } //Length: 8
	}

	private string System.Xml.IDtdEntityInfo.SystemId
	{
		 get { } //Length: 8
	}

	private string System.Xml.IDtdEntityInfo.Text
	{
		 get { } //Length: 8
	}

	internal string Text
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	internal string Url
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	internal SchemaEntity(XmlQualifiedName qname, bool isParameter) { }

	internal string get_BaseURI() { }

	internal bool get_DeclaredInExternal() { }

	internal string get_DeclaredURI() { }

	internal bool get_IsExternal() { }

	internal int get_Line() { }

	internal XmlQualifiedName get_Name() { }

	internal XmlQualifiedName get_NData() { }

	internal bool get_ParsingInProgress() { }

	internal int get_Pos() { }

	internal string get_Pubid() { }

	internal string get_Text() { }

	internal string get_Url() { }

	internal static bool IsPredefinedEntity(string n) { }

	internal void set_BaseURI(string value) { }

	internal void set_DeclaredInExternal(bool value) { }

	internal void set_DeclaredURI(string value) { }

	internal void set_IsExternal(bool value) { }

	internal void set_Line(int value) { }

	internal void set_NData(XmlQualifiedName value) { }

	internal void set_ParsingInProgress(bool value) { }

	internal void set_Pos(int value) { }

	internal void set_Pubid(string value) { }

	internal void set_Text(string value) { }

	internal void set_Url(string value) { }

	private string System.Xml.IDtdEntityInfo.get_BaseUriString() { }

	private string System.Xml.IDtdEntityInfo.get_DeclaredUriString() { }

	private bool System.Xml.IDtdEntityInfo.get_IsDeclaredInExternal() { }

	private bool System.Xml.IDtdEntityInfo.get_IsExternal() { }

	private bool System.Xml.IDtdEntityInfo.get_IsParameterEntity() { }

	private bool System.Xml.IDtdEntityInfo.get_IsUnparsedEntity() { }

	private int System.Xml.IDtdEntityInfo.get_LineNumber() { }

	private int System.Xml.IDtdEntityInfo.get_LinePosition() { }

	private string System.Xml.IDtdEntityInfo.get_Name() { }

	private string System.Xml.IDtdEntityInfo.get_PublicId() { }

	private string System.Xml.IDtdEntityInfo.get_SystemId() { }

	private string System.Xml.IDtdEntityInfo.get_Text() { }

}

