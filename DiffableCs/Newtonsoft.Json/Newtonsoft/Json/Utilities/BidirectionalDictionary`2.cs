namespace Newtonsoft.Json.Utilities;

internal class BidirectionalDictionary`2
{
	private readonly IDictionary<T, T> _firstToSecond; //Field offset: 0x0
	private readonly IDictionary<T, T> _secondToFirst; //Field offset: 0x0
	private readonly string _duplicateFirstErrorMessage; //Field offset: 0x0
	private readonly string _duplicateSecondErrorMessage; //Field offset: 0x0

	public BidirectionalDictionary`2() { }

	public BidirectionalDictionary`2(IEqualityComparer<T> firstEqualityComparer, IEqualityComparer<T> secondEqualityComparer) { }

	public BidirectionalDictionary`2(IEqualityComparer<T> firstEqualityComparer, IEqualityComparer<T> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage) { }

	public void Set(T first, T second) { }

	public bool TryGetByFirst(T first, out T second) { }

	public bool TryGetBySecond(T second, out T first) { }

}

