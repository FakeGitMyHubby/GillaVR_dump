namespace System.Security.Cryptography;

public sealed class OidCollection : T, IEqualityComparer<Nullable<T>>
{
	private readonly List<Oid> _list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 72
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public Oid Item
	{
		 get { } //Length: 88
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public OidCollection() { }

	public int Add(Oid oid) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public Oid get_Item(int index) { }

	public object get_SyncRoot() { }

	public OidEnumerator GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

