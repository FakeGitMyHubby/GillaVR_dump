namespace System.Runtime.Serialization;

internal delegate XmlFormatCollectionReaderDelegate
{

	public XmlFormatCollectionReaderDelegate(object object, nint method) { }

	public virtual object Invoke(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, CollectionDataContract collectionContract) { }

}

