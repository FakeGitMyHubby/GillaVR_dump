namespace System.Data;

[DefaultEvent("PositionChanged")]
[DefaultMember("Item")]
[DefaultProperty("Table")]
public class DataView : MarshalByValueComponent, T, Entry<BindingId, __Canon>, T, EventHandler<SocketAsyncEventArgs>, T, EventHandler<UnobservedTaskExceptionEventArgs>, T, EventHandler<XObjectChangeEventArgs>
{
	private sealed class DataRowTree
	{

		internal DataRowTree() { }

		protected override int CompareNode(DataRow record1, DataRow record2) { }

		protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2) { }

	}

	internal static ListChangedEventArgs s_resetEventArgs; //Field offset: 0x0
	private static int s_objectTypeCount; //Field offset: 0x8
	private DataViewManager _dataViewManager; //Field offset: 0x20
	private DataTable _table; //Field offset: 0x28
	private bool _locked; //Field offset: 0x30
	private Index _index; //Field offset: 0x38
	private Dictionary<string, Index> _findIndexes; //Field offset: 0x40
	private string _sort; //Field offset: 0x48
	private Comparison<DataRow> _comparison; //Field offset: 0x50
	private IFilter _rowFilter; //Field offset: 0x58
	private DataViewRowState _recordStates; //Field offset: 0x60
	private bool _shouldOpen; //Field offset: 0x64
	private bool _open; //Field offset: 0x65
	private bool _allowNew; //Field offset: 0x66
	private bool _allowEdit; //Field offset: 0x67
	private bool _allowDelete; //Field offset: 0x68
	private bool _applyDefaultSort; //Field offset: 0x69
	internal DataRow _addNewRow; //Field offset: 0x70
	private ListChangedEventArgs _addNewMoved; //Field offset: 0x78
	private ListChangedEventHandler _onListChanged; //Field offset: 0x80
	private DataTable _delayedTable; //Field offset: 0x88
	private string _delayedRowFilter; //Field offset: 0x90
	private string _delayedSort; //Field offset: 0x98
	private DataViewRowState _delayedRecordStates; //Field offset: 0xA0
	private bool _fInitInProgress; //Field offset: 0xA4
	private bool _fEndInitInProgress; //Field offset: 0xA5
	private Dictionary<DataRow, DataRowView> _rowViewCache; //Field offset: 0xA8
	private readonly Dictionary<DataRow, DataRowView> _rowViewBuffer; //Field offset: 0xB0
	private DataViewListener _dvListener; //Field offset: 0xB8
	private readonly int _objectID; //Field offset: 0xC0
	[CompilerGenerated]
	private EventHandler Initialized; //Field offset: 0xC8

	public event EventHandler Initialized
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ListChangedEventHandler ListChanged
	{
		 add { } //Length: 264
		 remove { } //Length: 264
	}

	[DefaultValue(True)]
	public bool AllowDelete
	{
		 get { } //Length: 8
	}

	[DefaultValue(True)]
	public bool AllowEdit
	{
		 get { } //Length: 8
	}

	[DefaultValue(True)]
	public bool AllowNew
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	public int Count
	{
		 get { } //Length: 80
	}

	private int CountFromIndex
	{
		 get { } //Length: 28
	}

	[Browsable(False)]
	public DataViewManager DataViewManager
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	public bool IsInitialized
	{
		 get { } //Length: 16
	}

	[Browsable(False)]
	protected bool IsOpen
	{
		 get { } //Length: 8
	}

	public DataRowView Item
	{
		 get { } //Length: 28
	}

	internal int ObjectID
	{
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	public virtual string RowFilter
	{
		 get { } //Length: 164
		 set { } //Length: 444
	}

	[DefaultValue(22)]
	public DataViewRowState RowStateFilter
	{
		 get { } //Length: 8
		 set { } //Length: 312
	}

	[DefaultValue(null)]
	public string Sort
	{
		 get { } //Length: 84
		 set { } //Length: 384
	}

	internal Comparison<DataRow> SortComparison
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
		 get { } //Length: 28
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
		 get { } //Length: 36
	}

	private ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		 get { } //Length: 56
	}

	private PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		 get { } //Length: 4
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

	private string System.ComponentModel.IBindingListView.Filter
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	private ListSortDescriptionCollection System.ComponentModel.IBindingListView.SortDescriptions
	{
		 get { } //Length: 4
	}

	private bool System.ComponentModel.IBindingListView.SupportsAdvancedSorting
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingListView.SupportsFiltering
	{
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[RefreshProperties(1)]
	[TypeConverter(typeof(DataTableTypeConverter))]
	public DataTable Table
	{
		 get { } //Length: 8
		 set { } //Length: 636
	}

	private static DataView() { }

	internal DataView(DataTable table, bool locked) { }

	public DataView(DataTable table) { }

	[CompilerGenerated]
	public void add_Initialized(EventHandler value) { }

	public void add_ListChanged(ListChangedEventHandler value) { }

	public virtual DataRowView AddNew() { }

	public void BeginInit() { }

	private void CheckOpen() { }

	private void CheckSort(string sort) { }

	internal void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	protected void Close() { }

	protected virtual void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	internal void ColumnCollectionChangedInternal(object sender, CollectionChangeEventArgs e) { }

	private void CopyTo(DataRowView[] array, int index) { }

	public void CopyTo(Array array, int index) { }

	private string CreateSortString(PropertyDescriptor property, ListSortDirection direction) { }

	public void Delete(int index) { }

	internal void Delete(DataRow row) { }

	protected override void Dispose(bool disposing) { }

	public void EndInit() { }

	internal void FinishAddNew(bool success) { }

	public bool get_AllowDelete() { }

	public bool get_AllowEdit() { }

	public bool get_AllowNew() { }

	public int get_Count() { }

	private int get_CountFromIndex() { }

	public DataViewManager get_DataViewManager() { }

	public bool get_IsInitialized() { }

	protected bool get_IsOpen() { }

	public DataRowView get_Item(int recordIndex) { }

	internal int get_ObjectID() { }

	public virtual string get_RowFilter() { }

	public DataViewRowState get_RowStateFilter() { }

	public string get_Sort() { }

	internal Comparison<DataRow> get_SortComparison() { }

	public DataTable get_Table() { }

	public IEnumerator GetEnumerator() { }

	internal virtual IFilter GetFilter() { }

	internal Index GetFindIndex(string column, bool keepIndex) { }

	private int GetRecord(int recordIndex) { }

	internal DataRow GetRow(int index) { }

	private DataRowView GetRowView(int record) { }

	private DataRowView GetRowView(DataRow dr) { }

	internal ListSortDescriptionCollection GetSortDescriptions() { }

	internal PropertyDescriptor GetSortProperty() { }

	protected virtual void IndexListChanged(object sender, ListChangedEventArgs e) { }

	internal void IndexListChangedInternal(ListChangedEventArgs e) { }

	internal int IndexOf(DataRowView rowview) { }

	private int IndexOfDataRowView(DataRowView rowview) { }

	internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove) { }

	private void OnInitialized() { }

	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	internal void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[CompilerGenerated]
	public void remove_Initialized(EventHandler value) { }

	public void remove_ListChanged(ListChangedEventHandler value) { }

	protected void Reset() { }

	internal void ResetRowViewCache() { }

	public virtual void set_RowFilter(string value) { }

	public void set_RowStateFilter(DataViewRowState value) { }

	public void set_Sort(string value) { }

	public void set_Table(DataTable value) { }

	internal void SetDataViewManager(DataViewManager dataViewManager) { }

	internal virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }

	internal void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int recordIndex) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int recordIndex, object value) { }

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

	private void System.ComponentModel.IBindingListView.ApplySort(ListSortDescriptionCollection sorts) { }

	private string System.ComponentModel.IBindingListView.get_Filter() { }

	private ListSortDescriptionCollection System.ComponentModel.IBindingListView.get_SortDescriptions() { }

	private bool System.ComponentModel.IBindingListView.get_SupportsAdvancedSorting() { }

	private bool System.ComponentModel.IBindingListView.get_SupportsFiltering() { }

	private void System.ComponentModel.IBindingListView.RemoveFilter() { }

	private void System.ComponentModel.IBindingListView.set_Filter(string value) { }

	private PropertyDescriptorCollection System.ComponentModel.ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors) { }

	private string System.ComponentModel.ITypedList.GetListName(PropertyDescriptor[] listAccessors) { }

	protected virtual void UpdateIndex(bool force) { }

	protected void UpdateIndex() { }

	internal void UpdateIndex(bool force, bool fireEvent) { }

}

