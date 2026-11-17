namespace System.Xml.Serialization;

public delegate XmlAttributeEventHandler
{

	public XmlAttributeEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, XmlAttributeEventArgs e) { }

}

