namespace System.Runtime.Remoting.Contexts;

public delegate CrossContextDelegate
{

	public CrossContextDelegate(object object, nint method) { }

	public virtual void Invoke() { }

}

