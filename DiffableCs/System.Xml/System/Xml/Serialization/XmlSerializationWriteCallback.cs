namespace System.Xml.Serialization;

public delegate XmlSerializationWriteCallback
{

	public XmlSerializationWriteCallback(object object, nint method) { }

	public virtual void Invoke(object o) { }

}

