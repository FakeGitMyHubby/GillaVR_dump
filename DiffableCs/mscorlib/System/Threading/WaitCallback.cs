namespace System.Threading;

public delegate WaitCallback
{

	public WaitCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

