namespace System.Xml.Schema;

public delegate XmlValueGetter
{

	public XmlValueGetter(object object, nint method) { }

	public virtual object Invoke() { }

}

