namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal sealed class ReadOnlyList : T3, T, T3
{
	private readonly IList _list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 164
	}

	public bool IsFixedSize
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 164
	}

	public object Item
	{
		 get { } //Length: 168
		 set { } //Length: 76
	}

	public object SyncRoot
	{
		 get { } //Length: 164
	}

	internal ReadOnlyList(IList list) { }

	public int Add(object value) { }

	public void Clear() { }

	public bool Contains(object value) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(int index) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	public int IndexOf(object value) { }

	public void Insert(int index, object value) { }

	public void Remove(object value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, object value) { }

}

