namespace System.Collections.ObjectModel;

public class Collection`1 : IEnumerable<KeyValue<TKey, TValue>>, T, IEnumerable<KeyValue<TKey, TValue>>, T, IEnumerable<KeyValue<TKey, TValue>>, T, IEnumerable<Record<TValue>>, T
{
	private IList<V> items; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 140
	}

	public V Item
	{
		 get { } //Length: 156
		 set { } //Length: 364
	}

	protected IList<V> Items
	{
		 get { } //Length: 8
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 144
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 188
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 300
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 144
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 156
		 set { } //Length: 352
	}

	public Collection`1() { }

	public Collection`1(IList<V> list) { }

	public void Add(V item) { }

	public void Clear() { }

	protected virtual void ClearItems() { }

	public bool Contains(V item) { }

	public void CopyTo(V[] array, int index) { }

	public int get_Count() { }

	public V get_Item(int index) { }

	protected IList<V> get_Items() { }

	public IEnumerator<V> GetEnumerator() { }

	public int IndexOf(V item) { }

	public void Insert(int index, V item) { }

	protected virtual void InsertItem(int index, V item) { }

	private static bool IsCompatibleObject(object value) { }

	public bool Remove(V item) { }

	public void RemoveAt(int index) { }

	protected virtual void RemoveItem(int index) { }

	public void set_Item(int index, V value) { }

	protected virtual void SetItem(int index, V item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

