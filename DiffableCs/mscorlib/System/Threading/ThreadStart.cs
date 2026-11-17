namespace System.Threading;

public delegate ThreadStart
{

	public ThreadStart(object object, nint method) { }

	public virtual void Invoke() { }

}

