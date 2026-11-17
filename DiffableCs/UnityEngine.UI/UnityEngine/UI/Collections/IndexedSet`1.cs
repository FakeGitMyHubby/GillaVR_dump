namespace UnityEngine.UI.Collections;

[DefaultMember("Item")]
internal class IndexedSet`1 : T, IEnumerable<TSource>, T, IEnumerable<TSource>
{
	private readonly List<T> m_List; //Field offset: 0x0
	private Dictionary<T, int> m_Dictionary; //Field offset: 0x0
	private int m_EnabledObjectCount; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 100
		 set { } //Length: 164
	}

	public IndexedSet`1() { }

	public void Add(T item) { }

	public void Add(T item, bool isActive) { }

	public bool AddUnique(T item, bool isActive = null) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public bool DisableItem(T item) { }

	public bool EnableItem(T item) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public bool Remove(T item) { }

	public void RemoveAll(Predicate<T> match) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	public void Sort(Comparison<T> sortLayoutFunction) { }

	private void Swap(int index1, int index2) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

