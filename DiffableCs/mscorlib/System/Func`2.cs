namespace System;

public delegate Func`2
{

	public Func`2(object object, nint method) { }

	public virtual TResult Invoke(T arg) { }

}

