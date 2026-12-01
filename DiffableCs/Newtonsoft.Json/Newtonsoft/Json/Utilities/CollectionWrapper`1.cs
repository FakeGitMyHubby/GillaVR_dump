namespace Newtonsoft.Json.Utilities;

internal class CollectionWrapper`1 : KeyValuePair<ulong, FontReference>, T, KeyValuePair<UnmanagedDataHandle, __Canon>, T, KeyValuePair<XPathNodeRef, XPathNodeRef>, T
{
	private readonly IList _list; //Field offset: 0x0
	private readonly ICollection<T> _genericCollection; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public virtual int Count
	{
		 get { } //Length: 280
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 280
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 116
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 280
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 248
		 set { } //Length: 476
	}

	public object UnderlyingCollection
	{
		 get { } //Length: 24
	}

	public CollectionWrapper`1(IList list) { }

	public CollectionWrapper`1(ICollection<T> list) { }

	public virtual void Add(T item) { }

	public virtual void Clear() { }

	public virtual bool Contains(T item) { }

	public virtual void CopyTo(T[] array, int arrayIndex) { }

	public virtual int get_Count() { }

	public virtual bool get_IsReadOnly() { }

	public object get_UnderlyingCollection() { }

	public virtual IEnumerator<T> GetEnumerator() { }

	private static bool IsCompatibleObject(object value) { }

	public virtual bool Remove(T item) { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

	private static void VerifyValueType(object value) { }

}

