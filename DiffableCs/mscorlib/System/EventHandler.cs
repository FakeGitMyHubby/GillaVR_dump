namespace System;

public delegate EventHandler
{

	public EventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, EventArgs e) { }

}

