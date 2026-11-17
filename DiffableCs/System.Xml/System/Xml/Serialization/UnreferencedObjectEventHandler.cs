namespace System.Xml.Serialization;

public delegate UnreferencedObjectEventHandler
{

	public UnreferencedObjectEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UnreferencedObjectEventArgs e) { }

}

