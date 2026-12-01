namespace System.Data;

public class DataViewSettingCollection : T, LifecycleScopeWithContext<T>
{
	private sealed class DataRowReferenceComparer : T
	{
		internal static readonly DataRowReferenceComparer s_default; //Field offset: 0x0

		private static DataRowReferenceComparer() { }

		private DataRowReferenceComparer() { }

		public bool Equals(DataRow x, DataRow y) { }

		public int GetHashCode(DataRow obj) { }

	}

	private readonly DataViewManager _dataViewManager; //Field offset: 0x10
	private readonly Hashtable _list; //Field offset: 0x18

	public virtual int Count
	{
		 get { } //Length: 60
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public virtual DataViewSetting Item
	{
		 get { } //Length: 264
		 set { } //Length: 176
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	internal DataViewSettingCollection(DataViewManager dataViewManager) { }

	public void CopyTo(Array ar, int index) { }

	public virtual int get_Count() { }

	public bool get_IsSynchronized() { }

	public virtual DataViewSetting get_Item(DataTable table) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	internal void Remove(DataTable table) { }

	public virtual void set_Item(DataTable table, DataViewSetting value) { }

}

