namespace System.Xml.Serialization;

public delegate XmlNodeEventHandler
{

	public XmlNodeEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, XmlNodeEventArgs e) { }

}

