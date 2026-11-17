namespace System;

internal interface IValueTupleInternal : T
{

	public int GetHashCode(IEqualityComparer comparer) { }

	public string ToStringEnd() { }

}

