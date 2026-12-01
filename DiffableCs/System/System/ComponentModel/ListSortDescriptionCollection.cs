namespace System.ComponentModel;

public class ListSortDescriptionCollection : IEqualityComparer<ElementPropertyPair>, T, IEquatable<TFirst>
{
	private ArrayList _sorts; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 32
	}

	public ListSortDescription Item
	{
		 get { } //Length: 152
		 set { } //Length: 76
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 4
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 4
		 set { } //Length: 76
	}

	public ListSortDescriptionCollection() { }

	public ListSortDescriptionCollection(ListSortDescription[] sorts) { }

	public bool Contains(object value) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public ListSortDescription get_Item(int index) { }

	public int IndexOf(object value) { }

	public void set_Item(int index, ListSortDescription value) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

