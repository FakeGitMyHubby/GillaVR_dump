namespace System;

public delegate ResolveEventHandler
{

	public ResolveEventHandler(object object, nint method) { }

	public virtual Assembly Invoke(object sender, ResolveEventArgs args) { }

}

