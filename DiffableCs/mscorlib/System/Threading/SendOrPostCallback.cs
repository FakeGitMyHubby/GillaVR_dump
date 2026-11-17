namespace System.Threading;

public delegate SendOrPostCallback
{

	public SendOrPostCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

