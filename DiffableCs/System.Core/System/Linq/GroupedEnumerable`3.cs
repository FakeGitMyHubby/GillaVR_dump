namespace System.Linq;

internal class GroupedEnumerable`3 : T, ICollection<T>
{
	private IEnumerable<TSource> source; //Field offset: 0x0
	private Func<TSource, TKey> keySelector; //Field offset: 0x0
	private Func<TSource, TElement> elementSelector; //Field offset: 0x0
	private IEqualityComparer<TKey> comparer; //Field offset: 0x0

	public GroupedEnumerable`3(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

