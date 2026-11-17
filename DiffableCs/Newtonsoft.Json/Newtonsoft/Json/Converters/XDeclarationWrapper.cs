namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XDeclarationWrapper : XObjectWrapper, DeferredArray<T>, T
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly XDeclaration <Declaration>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	internal XDeclaration Declaration
	{
		[CompilerGenerated]
		[NullableContext(1)]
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

	[NullableContext(1)]
	public XDeclarationWrapper(XDeclaration declaration) { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal XDeclaration get_Declaration() { }

	public string get_Encoding() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Standalone() { }

	public string get_Version() { }

	public void set_Encoding(string value) { }

	public void set_Standalone(string value) { }

}

