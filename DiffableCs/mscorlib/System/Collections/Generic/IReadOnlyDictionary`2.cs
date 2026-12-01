namespace System.Collections.Generic;

public interface IReadOnlyDictionary`2 : T, IEnumerable<Destination>, T
{

	public T Item
	{
		 get { } //Length: 0
	}

	public IEnumerable<T> Keys
	{
		 get { } //Length: 0
	}

	public IEnumerable<T> Values
	{
		 get { } //Length: 0
	}

	public bool ContainsKey(T key) { }

	public T get_Item(T key) { }

	public IEnumerable<T> get_Keys() { }

	public IEnumerable<T> get_Values() { }

	public bool TryGetValue(T key, out T value) { }

}

