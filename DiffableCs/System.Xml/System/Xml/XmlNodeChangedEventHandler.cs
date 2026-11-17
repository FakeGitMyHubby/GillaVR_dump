namespace System.Xml;

public delegate XmlNodeChangedEventHandler
{

	public XmlNodeChangedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, XmlNodeChangedEventArgs e) { }

}

