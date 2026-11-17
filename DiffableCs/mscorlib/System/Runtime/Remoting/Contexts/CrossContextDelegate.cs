namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
public delegate CrossContextDelegate
{

	public CrossContextDelegate(object object, nint method) { }

	public virtual void Invoke() { }

}

