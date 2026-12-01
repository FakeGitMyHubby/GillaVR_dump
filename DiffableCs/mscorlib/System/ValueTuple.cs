namespace System;

public struct ValueTuple : ICollectionPropertyBag<TKey, KeyValuePair<TValue, TDictionary>>, T, ICollectionPropertyBag<TSet, TElement>, T, ICollection<TContainer>, T, ICollection<TKey>
{

	private int System.Runtime.CompilerServices.ITuple.Length
	{
		 get { } //Length: 8
	}

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7, int h8) { }

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6) { }

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5) { }

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4) { }

	internal static int CombineHashCodes(int h1, int h2, int h3) { }

	internal static int CombineHashCodes(int h1, int h2) { }

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7) { }

	public int CompareTo(ValueTuple other) { }

	public static ValueTuple<T3, T4> Create(T3 item1, T4 item2) { }

	public override bool Equals(object obj) { }

	public bool Equals(ValueTuple other) { }

	public override int GetHashCode() { }

	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private int System.IComparable.CompareTo(object other) { }

	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	private string System.IValueTupleInternal.ToStringEnd() { }

	private int System.Runtime.CompilerServices.ITuple.get_Length() { }

	public override string ToString() { }

}

