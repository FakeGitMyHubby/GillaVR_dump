namespace System.Xml.Linq;

public abstract class XObject : PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest>
{
	internal XContainer parent; //Field offset: 0x10
	internal object annotations; //Field offset: 0x18

	public string BaseUri
	{
		 get { } //Length: 128
	}

	internal bool HasBaseUri
	{
		 get { } //Length: 84
	}

	public abstract XmlNodeType NodeType
	{
		 get { } //Length: 0
	}

	public XElement Parent
	{
		 get { } //Length: 124
	}

	private int System.Xml.IXmlLineInfo.LineNumber
	{
		 get { } //Length: 84
	}

	private int System.Xml.IXmlLineInfo.LinePosition
	{
		 get { } //Length: 84
	}

	internal XObject() { }

	public void AddAnnotation(object annotation) { }

	public TValue Annotation() { }

	private object AnnotationForSealedType(Type type) { }

	public string get_BaseUri() { }

	internal bool get_HasBaseUri() { }

	public abstract XmlNodeType get_NodeType() { }

	public XElement get_Parent() { }

	internal SaveOptions GetSaveOptionsFromAnnotations() { }

	internal bool NotifyChanged(object sender, XObjectChangeEventArgs e) { }

	internal bool NotifyChanging(object sender, XObjectChangeEventArgs e) { }

	internal void SetBaseUri(string baseUri) { }

	internal void SetLineInfo(int lineNumber, int linePosition) { }

	internal bool SkipNotify() { }

	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

}

