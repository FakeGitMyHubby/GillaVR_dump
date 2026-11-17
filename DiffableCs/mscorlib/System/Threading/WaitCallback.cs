namespace System.Threading;

[ComVisible(True)]
public delegate WaitCallback
{

	public WaitCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

