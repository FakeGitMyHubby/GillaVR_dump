namespace System;

public delegate EventHandler`1
{

	public EventHandler`1(object object, nint method) { }

	public virtual void Invoke(object sender, TEventArgs e) { }

}

