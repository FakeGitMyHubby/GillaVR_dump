namespace System;

public class Tuple`4 : IAudioOut<T>, T, IAudioOut<T>, T, ICollectionMarshallingAccessor<T>
{
	private readonly T2 m_Item1; //Field offset: 0x0
	private readonly T3 m_Item2; //Field offset: 0x0
	private readonly T1 m_Item3; //Field offset: 0x0
	private readonly T2 m_Item4; //Field offset: 0x0

	public T2 Item1
	{
		 get { } //Length: 8
	}

	public T3 Item2
	{
		 get { } //Length: 8
	}

	public T1 Item3
	{
		 get { } //Length: 8
	}

	public T2 Item4
	{
		 get { } //Length: 8
	}

	private int System.Runtime.CompilerServices.ITuple.Length
	{
		 get { } //Length: 8
	}

	public Tuple`4(T2 item1, T3 item2, T1 item3, T2 item4) { }

	public override bool Equals(object obj) { }

	public T2 get_Item1() { }

	public T3 get_Item2() { }

	public T1 get_Item3() { }

	public T2 get_Item4() { }

	public override int GetHashCode() { }

	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private int System.IComparable.CompareTo(object obj) { }

	private string System.ITupleInternal.ToString(StringBuilder sb) { }

	private int System.Runtime.CompilerServices.ITuple.get_Length() { }

	public override string ToString() { }

}

