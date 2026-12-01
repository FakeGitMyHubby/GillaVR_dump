namespace System;

public struct ValueTuple`6 : IComparable<TValue>, T, IComparable<T>, T, IComparable<TGetter>, T, IComparable<FixedList4096Bytes<T>>
{
	public T4 Item1; //Field offset: 0x0
	public T5 Item2; //Field offset: 0x0
	public T1 Item3; //Field offset: 0x0
	public T2 Item4; //Field offset: 0x0
	public T3 Item5; //Field offset: 0x0
	public T4 Item6; //Field offset: 0x0

	private int System.Runtime.CompilerServices.ITuple.Length
	{
		 get { } //Length: 8
	}

	public ValueTuple`6(T4 item1, T5 item2, T1 item3, T2 item4, T3 item5, T4 item6) { }

	public int CompareTo(ValueTuple<T4, T5, T1, T2, T3, T4> other) { }

	public override bool Equals(object obj) { }

	public bool Equals(ValueTuple<T4, T5, T1, T2, T3, T4> other) { }

	public override int GetHashCode() { }

	private int GetHashCodeCore(IEqualityComparer comparer) { }

	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private int System.IComparable.CompareTo(object other) { }

	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	private string System.IValueTupleInternal.ToStringEnd() { }

	private int System.Runtime.CompilerServices.ITuple.get_Length() { }

	public override string ToString() { }

}

