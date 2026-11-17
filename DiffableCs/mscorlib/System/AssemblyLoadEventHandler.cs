namespace System;

public delegate AssemblyLoadEventHandler
{

	public AssemblyLoadEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, AssemblyLoadEventArgs args) { }

}

