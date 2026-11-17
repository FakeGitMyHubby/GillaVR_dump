namespace System.Data;

public class DataViewManager : MarshalByValueComponent, T, FindTransform<TResult>, T, FindTransform<string>, T
{
	private static NotSupportedException s_notSupported; //Field offset: 0x0
	private DataViewSettingCollection _dataViewSettingsCollection; //Field offset: 0x20
	private DataSet _dataSet; //Field offset: 0x28
	private DataViewManagerListItemTypeDescriptor _item; //Field offset: 0x30
	private bool _locked; //Field offset: 0x38
	internal int _nViews; //Field offset: 0x3C
	[CompilerGenerated]
	private ListChangedEventHandler ListChanged; //Field offset: 0x40

	public event ListChangedEventHandler ListChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[DefaultValue(null)]
	public DataSet DataSet
	{
		 get { } //Length: 8
	}

	[DesignerSerializationVisibility(2)]
	public DataViewSettingCollection DataViewSettings
	{
		 get { } //Length: 8
	}

	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		 set { } //Length: 40
	}

	private bool System.ComponentModel.IBindingList.AllowEdit
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.AllowNew
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.AllowRemove
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.IsSorted
	{
		 get { } //Length: 64
	}

	private ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		 get { } //Length: 64
	}

	private PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		 get { } //Length: 64
	}

	private bool System.ComponentModel.IBindingList.SupportsChangeNotification
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.SupportsSearching
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.SupportsSorting
	{
		 get { } //Length: 8
	}

	private static DataViewManager() { }

	internal DataViewManager(DataSet dataSet, bool locked) { }

	[CompilerGenerated]
	public void add_ListChanged(ListChangedEventHandler value) { }

	public DataView CreateDataView(DataTable table) { }

	public DataSet get_DataSet() { }

	public DataViewSettingCollection get_DataViewSettings() { }

	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	protected virtual void RelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[CompilerGenerated]
	public void remove_ListChanged(ListChangedEventHandler value) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

	private void System.ComponentModel.IBindingList.AddIndex(PropertyDescriptor property) { }

	private object System.ComponentModel.IBindingList.AddNew() { }

	private void System.ComponentModel.IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction) { }

	private int System.ComponentModel.IBindingList.Find(PropertyDescriptor property, object key) { }

	private bool System.ComponentModel.IBindingList.get_AllowEdit() { }

	private bool System.ComponentModel.IBindingList.get_AllowNew() { }

	private bool System.ComponentModel.IBindingList.get_AllowRemove() { }

	private bool System.ComponentModel.IBindingList.get_IsSorted() { }

	private ListSortDirection System.ComponentModel.IBindingList.get_SortDirection() { }

	private PropertyDescriptor System.ComponentModel.IBindingList.get_SortProperty() { }

	private bool System.ComponentModel.IBindingList.get_SupportsChangeNotification() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSearching() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSorting() { }

	private void System.ComponentModel.IBindingList.RemoveIndex(PropertyDescriptor property) { }

	private void System.ComponentModel.IBindingList.RemoveSort() { }

	private PropertyDescriptorCollection System.ComponentModel.ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors) { }

	private string System.ComponentModel.ITypedList.GetListName(PropertyDescriptor[] listAccessors) { }

	protected virtual void TableCollectionChanged(object sender, CollectionChangeEventArgs e) { }

}

