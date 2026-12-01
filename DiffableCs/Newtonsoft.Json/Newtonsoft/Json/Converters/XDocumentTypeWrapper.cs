namespace Newtonsoft.Json.Converters;

internal class XDocumentTypeWrapper : XObjectWrapper, T, LckResult<MuxerConfig>
{
	private readonly XDocumentType _documentType; //Field offset: 0x18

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
		 get { } //Length: 24
	}

	public string Public
	{
		 get { } //Length: 24
	}

	public string System
	{
		 get { } //Length: 24
	}

	public XDocumentTypeWrapper(XDocumentType documentType) { }

	public string get_InternalSubset() { }

	public override string get_LocalName() { }

	public string get_Name() { }

	public string get_Public() { }

	public string get_System() { }

}

