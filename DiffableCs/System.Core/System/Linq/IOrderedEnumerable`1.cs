namespace System.Linq;

public interface IOrderedEnumerable`1 : IAudioOut<float>, T
{

	public IOrderedEnumerable<TElement> CreateOrderedEnumerable(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

}

