namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
public delegate HeaderHandler
{

	public HeaderHandler(object object, nint method) { }

	public virtual object Invoke(Header[] headers) { }

}

