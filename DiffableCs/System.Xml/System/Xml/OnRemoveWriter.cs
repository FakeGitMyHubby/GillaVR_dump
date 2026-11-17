namespace System.Xml;

internal delegate OnRemoveWriter
{

	public OnRemoveWriter(object object, nint method) { }

	public virtual void Invoke(XmlRawWriter writer) { }

}

