namespace System;

public delegate Converter`2
{

	public Converter`2(object object, nint method) { }

	public virtual TOutput Invoke(TInput input) { }

}

