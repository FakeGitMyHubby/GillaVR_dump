namespace Newtonsoft.Json.Converters;

internal class XDeclarationWrapper : XObjectWrapper, T, LckResult<LckDescriptor>
{
	private readonly XDeclaration <Declaration>k__BackingField; //Field offset: 0x18

	internal XDeclaration Declaration
	{
		 get { } //Length: 8
	}

	public string Encoding
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public string Standalone
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public string Version
	{
		 get { } //Length: 24
	}

	public XDeclarationWrapper(XDeclaration declaration) { }

	internal XDeclaration get_Declaration() { }

	public string get_Encoding() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Standalone() { }

	public string get_Version() { }

	public void set_Encoding(string value) { }

	public void set_Standalone(string value) { }

}

