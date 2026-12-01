namespace System.Linq;

internal class EnumerableSorter`2
{
	internal Func<TKey, TElement> keySelector; //Field offset: 0x0
	internal IComparer<TElement> comparer; //Field offset: 0x0
	internal bool descending; //Field offset: 0x0
	internal EnumerableSorter<TKey> next; //Field offset: 0x0
	internal TElement[] keys; //Field offset: 0x0

	internal EnumerableSorter`2(Func<TKey, TElement> keySelector, IComparer<TElement> comparer, bool descending, EnumerableSorter<TKey> next) { }

	internal override int CompareKeys(int index1, int index2) { }

	internal override void ComputeKeys(TKey[] elements, int count) { }

}

