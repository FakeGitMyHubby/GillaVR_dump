namespace System.Threading;

public delegate ContextCallback
{

	public ContextCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

