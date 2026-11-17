namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[DefaultMember("Item")]
public class Collection`1 : TKey, T, T, T, T, T, TService, T
{
	private IList<T> items; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 140
	}

	public T Item
	{
		 get { } //Length: 156
		 set { } //Length: 364
	}

	protected IList<T> Items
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

	public Collection`1(IList<T> list) { }

	public void Add(T item) { }

	public void Clear() { }

	protected virtual void ClearItems() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int index) { }

	public int get_Count() { }

	public T get_Item(int index) { }

	protected IList<T> get_Items() { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	protected virtual void InsertItem(int index, T item) { }

	private static bool IsCompatibleObject(object value) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	protected virtual void RemoveItem(int index) { }

	public void set_Item(int index, T value) { }

	protected virtual void SetItem(int index, T item) { }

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

