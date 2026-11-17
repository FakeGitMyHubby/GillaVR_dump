namespace System.Linq;

internal abstract class OrderedEnumerable`1 : ICollection<T>, T, ICollection<TKey>
{
	internal struct Slot
	{
		internal int hashCode; //Field offset: 0x0
		internal TElement value; //Field offset: 0x0
		internal int next; //Field offset: 0x0

	}

	internal IEnumerable<TElement> source; //Field offset: 0x0

	protected OrderedEnumerable`1() { }

	internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__1))]
	public IEnumerator<TElement> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private IOrderedEnumerable<TElement> System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

}

