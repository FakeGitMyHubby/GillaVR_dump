namespace System.Threading;

[ComVisible(True)]
public delegate WaitOrTimerCallback
{

	public WaitOrTimerCallback(object object, nint method) { }

	public virtual void Invoke(object state, bool timedOut) { }

}

