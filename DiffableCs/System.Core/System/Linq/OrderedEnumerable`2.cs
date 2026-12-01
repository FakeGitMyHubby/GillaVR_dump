namespace System.Linq;

internal class OrderedEnumerable`2
{
	internal OrderedEnumerable<TElement> parent; //Field offset: 0x0
	internal Func<TElement, TElement> keySelector; //Field offset: 0x0
	internal IComparer<TElement> comparer; //Field offset: 0x0
	internal bool descending; //Field offset: 0x0

	internal OrderedEnumerable`2(IEnumerable<TElement> source, Func<TElement, TElement> keySelector, IComparer<TElement> comparer, bool descending) { }

	internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }

}

