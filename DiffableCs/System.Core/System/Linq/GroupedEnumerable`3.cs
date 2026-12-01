namespace System.Linq;

internal class GroupedEnumerable`3 : List<PathFilter>, T
{
	private IEnumerable<TElement> source; //Field offset: 0x0
	private Func<TElement, TElement> keySelector; //Field offset: 0x0
	private Func<TElement, TSource> elementSelector; //Field offset: 0x0
	private IEqualityComparer<TElement> comparer; //Field offset: 0x0

	public GroupedEnumerable`3(IEnumerable<TElement> source, Func<TElement, TElement> keySelector, Func<TElement, TSource> elementSelector, IEqualityComparer<TElement> comparer) { }

	public IEnumerator<IGrouping<TElement, TSource>> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

