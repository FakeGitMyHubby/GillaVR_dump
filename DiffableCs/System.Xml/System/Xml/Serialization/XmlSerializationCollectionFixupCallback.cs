namespace System.Xml.Serialization;

public delegate XmlSerializationCollectionFixupCallback
{

	public XmlSerializationCollectionFixupCallback(object object, nint method) { }

	public virtual void Invoke(object collection, object collectionItems) { }

}

