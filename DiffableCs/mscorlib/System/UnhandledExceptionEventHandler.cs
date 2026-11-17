namespace System;

public delegate UnhandledExceptionEventHandler
{

	public UnhandledExceptionEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UnhandledExceptionEventArgs e) { }

}

