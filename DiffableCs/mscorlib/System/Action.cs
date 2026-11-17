namespace System;

public delegate Action
{

	public Action(object object, nint method) { }

	public virtual void Invoke() { }

}

