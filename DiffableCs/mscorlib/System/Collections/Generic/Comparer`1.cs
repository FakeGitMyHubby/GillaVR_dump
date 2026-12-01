namespace System.Collections.Generic;

public abstract class Comparer`1 : IEnumerable<nint>, T
{
	private static Comparer<TKey> defaultComparer; //Field offset: 0x0

	public static Comparer<TKey> Default
	{
		 get { } //Length: 204
	}

	protected Comparer`1() { }

	public abstract int Compare(TKey x, TKey y) { }

	public static Comparer<TKey> Create(Comparison<TKey> comparison) { }

	private static Comparer<TKey> CreateComparer() { }

	public static Comparer<TKey> get_Default() { }

	private int System.Collections.IComparer.Compare(object x, object y) { }

}

