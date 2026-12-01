namespace System.Collections.ObjectModel;

public abstract class KeyedCollection`2
{
	private readonly IEqualityComparer<T> comparer; //Field offset: 0x0
	private Dictionary<T, T> dict; //Field offset: 0x0
	private int keyCount; //Field offset: 0x0
	private readonly int threshold; //Field offset: 0x0

	protected IDictionary<T, T> Dictionary
	{
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 168
	}

	private List<T> Items
	{
		 get { } //Length: 116
	}

	protected KeyedCollection`2() { }

	protected KeyedCollection`2(IEqualityComparer<T> comparer) { }

	protected KeyedCollection`2(IEqualityComparer<T> comparer, int dictionaryCreationThreshold) { }

	private void AddKey(T key, T item) { }

	protected override void ClearItems() { }

	public bool Contains(T key) { }

	private void CreateDictionary() { }

	protected IDictionary<T, T> get_Dictionary() { }

	public T get_Item(T key) { }

	private List<T> get_Items() { }

	protected abstract T GetKeyForItem(T item) { }

	protected override void InsertItem(int index, T item) { }

	protected override void RemoveItem(int index) { }

	private void RemoveKey(T key) { }

	protected override void SetItem(int index, T item) { }

	public bool TryGetValue(T key, out T item) { }

}

