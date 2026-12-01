namespace System.Threading;

public delegate TimerCallback
{

	public TimerCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

