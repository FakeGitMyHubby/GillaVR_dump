namespace System.Runtime.Serialization;

internal delegate XmlFormatCollectionWriterDelegate
{

	public XmlFormatCollectionWriterDelegate(object object, nint method) { }

	public virtual void Invoke(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context, CollectionDataContract dataContract) { }

}

