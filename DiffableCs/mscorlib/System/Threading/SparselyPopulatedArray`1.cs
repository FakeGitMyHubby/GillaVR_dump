namespace System.Threading;

internal class SparselyPopulatedArray`1
{
	private readonly SparselyPopulatedArrayFragment<T> _head; //Field offset: 0x0
	private SparselyPopulatedArrayFragment<T> _tail; //Field offset: 0x0

	internal SparselyPopulatedArrayFragment<T> Tail
	{
		 get { } //Length: 24
	}

	internal SparselyPopulatedArray`1(int initialSize) { }

	internal SparselyPopulatedArrayAddInfo<T> Add(T element) { }

	internal SparselyPopulatedArrayFragment<T> get_Tail() { }

}

