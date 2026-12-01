namespace Newtonsoft.Json.Converters;

internal class XmlDocumentTypeWrapper : XmlNodeWrapper, LckResult<CameraTrackDescriptor>, T
{
	private readonly XmlDocumentType _documentType; //Field offset: 0x28

	public string InternalSubset
	{
		 get { } //Length: 24
	}

	public override string LocalName
	{
		 get { } //Length: 64
	}

	public string Name
	{
		 get { } //Length: 28
	}

	public string Public
	{
		 get { } //Length: 24
	}

	public string System
	{
		 get { } //Length: 24
	}

	public XmlDocumentTypeWrapper(XmlDocumentType documentType) { }

	public string get_InternalSubset() { }

	public override string get_LocalName() { }

	public string get_Name() { }

	public string get_Public() { }

	public string get_System() { }

}

