namespace System;

public delegate ConsoleCancelEventHandler
{

	public ConsoleCancelEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, ConsoleCancelEventArgs e) { }

}

