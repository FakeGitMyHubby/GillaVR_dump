namespace System;

public delegate Comparison`1
{

	public Comparison`1(object object, nint method) { }

	public virtual int Invoke(T x, T y) { }

}

