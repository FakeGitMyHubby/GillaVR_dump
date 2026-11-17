namespace System.Threading;

public delegate ParameterizedThreadStart
{

	public ParameterizedThreadStart(object object, nint method) { }

	public virtual void Invoke(object obj) { }

}

