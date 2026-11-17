namespace System.Collections.Generic;

[TypeDependency("System.Collections.Generic.ObjectComparer`1")]
public abstract class Comparer`1 : TElement, T
{
	private static Comparer<T> defaultComparer; //Field offset: 0x0

	public static Comparer<T> Default
	{
		 get { } //Length: 204
	}

	protected Comparer`1() { }

	public abstract int Compare(T x, T y) { }

	public static Comparer<T> Create(Comparison<T> comparison) { }

	private static Comparer<T> CreateComparer() { }

	public static Comparer<T> get_Default() { }

	private int System.Collections.IComparer.Compare(object x, object y) { }

}

