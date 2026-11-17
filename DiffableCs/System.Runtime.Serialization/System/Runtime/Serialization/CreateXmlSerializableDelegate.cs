namespace System.Runtime.Serialization;

internal delegate CreateXmlSerializableDelegate
{

	public CreateXmlSerializableDelegate(object object, nint method) { }

	public virtual IXmlSerializable Invoke() { }

}

