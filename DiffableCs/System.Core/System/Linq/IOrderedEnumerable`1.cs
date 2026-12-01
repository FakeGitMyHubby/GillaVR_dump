namespace System.Linq;

public interface IOrderedEnumerable`1 : T, List<OccluderSubviewUpdate>
{

	public IOrderedEnumerable<TElement> CreateOrderedEnumerable(Func<TElement, TElement> keySelector, IComparer<TElement> comparer, bool descending) { }

}

