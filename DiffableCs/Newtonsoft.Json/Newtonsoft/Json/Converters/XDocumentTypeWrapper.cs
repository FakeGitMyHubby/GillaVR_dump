namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XDocumentTypeWrapper : XObjectWrapper, DeferredArray<DrawBufferRange>, T
{
	[Nullable(1)]
	private readonly XDocumentType _documentType; //Field offset: 0x18

	public string InternalSubset
	{
		 get { } //Length: 24
	}

	public override string LocalName
	{
		 get { } //Length: 64
	}

	[Nullable(1)]
	public string Name
	{
		[NullableContext(1)]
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

	[NullableContext(1)]
	public XDocumentTypeWrapper(XDocumentType documentType) { }

	public string get_InternalSubset() { }

	public override string get_LocalName() { }

	[NullableContext(1)]
	public string get_Name() { }

	public string get_Public() { }

	public string get_System() { }

}

