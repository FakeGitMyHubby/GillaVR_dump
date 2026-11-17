namespace System.Threading;

internal struct SparselyPopulatedArrayAddInfo`1
{
	private SparselyPopulatedArrayFragment<T> _source; //Field offset: 0x0
	private int _index; //Field offset: 0x0

	internal int Index
	{
		 get { } //Length: 8
	}

	internal SparselyPopulatedArrayFragment<T> Source
	{
		 get { } //Length: 8
	}

	internal SparselyPopulatedArrayAddInfo`1(SparselyPopulatedArrayFragment<T> source, int index) { }

	internal int get_Index() { }

	internal SparselyPopulatedArrayFragment<T> get_Source() { }

}

