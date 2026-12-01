namespace System.Runtime.Remoting.Messaging;

public delegate HeaderHandler
{

	public HeaderHandler(object object, nint method) { }

	public virtual object Invoke(Header[] headers) { }

}

