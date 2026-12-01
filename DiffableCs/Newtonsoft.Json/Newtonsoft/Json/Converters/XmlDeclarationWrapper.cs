namespace Newtonsoft.Json.Converters;

internal class XmlDeclarationWrapper : XmlNodeWrapper, LckResult<CameraResolutionDescriptor>, T
{
	private readonly XmlDeclaration _declaration; //Field offset: 0x28

	public string Encoding
	{
		 get { } //Length: 24
		 set { } //Length: 24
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

	public XmlDeclarationWrapper(XmlDeclaration declaration) { }

	public string get_Encoding() { }

	public string get_Standalone() { }

	public string get_Version() { }

	public void set_Encoding(string value) { }

	public void set_Standalone(string value) { }

}

