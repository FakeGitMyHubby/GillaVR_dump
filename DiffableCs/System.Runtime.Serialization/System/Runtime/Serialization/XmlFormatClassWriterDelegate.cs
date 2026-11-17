namespace System.Runtime.Serialization;

internal delegate XmlFormatClassWriterDelegate
{

	public XmlFormatClassWriterDelegate(object object, nint method) { }

	public virtual void Invoke(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context, ClassDataContract dataContract) { }

}

