namespace System.Runtime.Serialization;

internal delegate XmlFormatGetOnlyCollectionReaderDelegate
{

	public XmlFormatGetOnlyCollectionReaderDelegate(object object, nint method) { }

	public virtual void Invoke(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, CollectionDataContract collectionContract) { }

}

