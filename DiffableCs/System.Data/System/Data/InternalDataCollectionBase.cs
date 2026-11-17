namespace System.Data;

public class InternalDataCollectionBase : Entry<ValueTuple<__Canon, __Il2CppInt32Enum>, __Canon>, T
{
	internal static readonly CollectionChangeEventArgs s_refreshEventArgs; //Field offset: 0x0

	[Browsable(False)]
	public virtual int Count
	{
		 get { } //Length: 44
	}

	[Browsable(False)]
	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	protected virtual ArrayList List
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	public object SyncRoot
	{
		 get { } //Length: 4
	}

	private static InternalDataCollectionBase() { }

	public InternalDataCollectionBase() { }

	public virtual void CopyTo(Array ar, int index) { }

	public virtual int get_Count() { }

	public bool get_IsSynchronized() { }

	protected virtual ArrayList get_List() { }

	public object get_SyncRoot() { }

	public virtual IEnumerator GetEnumerator() { }

	internal int NamesEqual(string s1, string s2, bool fCaseSensitive, CultureInfo locale) { }

}

