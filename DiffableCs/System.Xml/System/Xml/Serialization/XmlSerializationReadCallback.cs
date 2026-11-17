namespace System.Xml.Serialization;

public delegate XmlSerializationReadCallback
{

	public XmlSerializationReadCallback(object object, nint method) { }

	public virtual object Invoke() { }

}

