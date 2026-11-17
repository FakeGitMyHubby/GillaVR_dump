namespace System.Xml.Serialization;

public delegate XmlElementEventHandler
{

	public XmlElementEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, XmlElementEventArgs e) { }

}

