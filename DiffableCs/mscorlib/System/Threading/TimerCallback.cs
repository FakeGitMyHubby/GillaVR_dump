namespace System.Threading;

[ComVisible(True)]
public delegate TimerCallback
{

	public TimerCallback(object object, nint method) { }

	public virtual void Invoke(object state) { }

}

