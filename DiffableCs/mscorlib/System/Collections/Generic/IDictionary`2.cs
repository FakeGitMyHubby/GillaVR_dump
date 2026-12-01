namespace System.Collections.Generic;

public interface IDictionary`2 : IEnumerable<Color>, T, IEnumerable<Column>
{

	public T Item
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ICollection<T> Keys
	{
		 get { } //Length: 0
	}

	public ICollection<T> Values
	{
		 get { } //Length: 0
	}

	public void Add(T key, T value) { }

	public bool ContainsKey(T key) { }

	public T get_Item(T key) { }

	public ICollection<T> get_Keys() { }

	public ICollection<T> get_Values() { }

	public bool Remove(T key) { }

	public void set_Item(T key, T value) { }

	public bool TryGetValue(T key, out T value) { }

}

