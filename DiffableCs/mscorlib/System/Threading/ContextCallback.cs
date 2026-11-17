namespace System.Threading;

[ComVisible(True)]
public delegate ContextCallback
{

	public ContextCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

