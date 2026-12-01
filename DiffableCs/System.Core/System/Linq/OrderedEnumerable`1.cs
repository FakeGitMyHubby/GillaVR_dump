namespace System.Linq;

internal abstract class OrderedEnumerable`1 : T, List<PerformanceBottleneck>, T
{
	internal struct Slot
	{
		internal int hashCode; //Field offset: 0x0
		internal TKey value; //Field offset: 0x0
		internal int next; //Field offset: 0x0

	}

	internal IEnumerable<TKey> source; //Field offset: 0x0

	protected OrderedEnumerable`1() { }

	internal abstract EnumerableSorter<TKey> GetEnumerableSorter(EnumerableSorter<TKey> next) { }

	public IEnumerator<TKey> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private IOrderedEnumerable<TKey> System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable(Func<TKey, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

}

