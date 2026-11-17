namespace System.Xml.Serialization;

public delegate XmlSerializationFixupCallback
{

	public XmlSerializationFixupCallback(object object, nint method) { }

	public virtual void Invoke(object fixup) { }

}

