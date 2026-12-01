namespace System.ComponentModel;

public class BindingList`1 : T, IEqualityComparer<NetworkObjectNestingKey>, T, IEqualityComparer<NetworkPrefabRef>, T, IEqualityComparer<object>
{
	private int addNewPos; //Field offset: 0x0
	private bool raiseListChangedEvents; //Field offset: 0x0
	private bool raiseItemChangedEvents; //Field offset: 0x0
	private PropertyDescriptorCollection _itemTypeProperties; //Field offset: 0x0
	private PropertyChangedEventHandler _propertyChangedEventHandler; //Field offset: 0x0
	private AddingNewEventHandler _onAddingNew; //Field offset: 0x0
	private ListChangedEventHandler _onListChanged; //Field offset: 0x0
	private int _lastChangeIndex; //Field offset: 0x0
	private bool allowNew; //Field offset: 0x0
	private bool allowEdit; //Field offset: 0x0
	private bool allowRemove; //Field offset: 0x0
	private bool userSetAllowNew; //Field offset: 0x0

	public event AddingNewEventHandler AddingNew
	{
		 add { } //Length: 280
		 remove { } //Length: 280
	}

	public event ListChangedEventHandler ListChanged
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	private bool AddingNewHandled
	{
		 get { } //Length: 52
	}

	public bool AllowEdit
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public bool AllowNew
	{
		 get { } //Length: 56
		 set { } //Length: 132
	}

	public bool AllowRemove
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	protected virtual bool IsSortedCore
	{
		 get { } //Length: 8
	}

	private bool ItemTypeHasDefaultConstructor
	{
		 get { } //Length: 288
	}

	public bool RaiseListChangedEvents
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected virtual ListSortDirection SortDirectionCore
	{
		 get { } //Length: 8
	}

	protected virtual PropertyDescriptor SortPropertyCore
	{
		 get { } //Length: 8
	}

	protected virtual bool SupportsChangeNotificationCore
	{
		 get { } //Length: 8
	}

	protected virtual bool SupportsSearchingCore
	{
		 get { } //Length: 8
	}

	protected virtual bool SupportsSortingCore
	{
		 get { } //Length: 8
	}

	private bool System.ComponentModel.IBindingList.AllowEdit
	{
		 get { } //Length: 20
	}

	private bool System.ComponentModel.IBindingList.AllowNew
	{
		 get { } //Length: 20
	}

	private bool System.ComponentModel.IBindingList.AllowRemove
	{
		 get { } //Length: 20
	}

	private bool System.ComponentModel.IBindingList.IsSorted
	{
		 get { } //Length: 16
	}

	private ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		 get { } //Length: 16
	}

	private PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		 get { } //Length: 16
	}

	private bool System.ComponentModel.IBindingList.SupportsChangeNotification
	{
		 get { } //Length: 16
	}

	private bool System.ComponentModel.IBindingList.SupportsSearching
	{
		 get { } //Length: 16
	}

	private bool System.ComponentModel.IBindingList.SupportsSorting
	{
		 get { } //Length: 16
	}

	private bool System.ComponentModel.IRaiseItemChangedEvents.RaisesItemChangedEvents
	{
		 get { } //Length: 8
	}

	public BindingList`1() { }

	public BindingList`1(IList<TContainer> list) { }

	public void add_AddingNew(AddingNewEventHandler value) { }

	public void add_ListChanged(ListChangedEventHandler value) { }

	public TContainer AddNew() { }

	protected virtual object AddNewCore() { }

	protected virtual void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction) { }

	public virtual void CancelNew(int itemIndex) { }

	private void Child_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	protected override void ClearItems() { }

	public virtual void EndNew(int itemIndex) { }

	protected virtual int FindCore(PropertyDescriptor prop, object key) { }

	private object FireAddingNew() { }

	private void FireListChanged(ListChangedType type, int index) { }

	private bool get_AddingNewHandled() { }

	public bool get_AllowEdit() { }

	public bool get_AllowNew() { }

	public bool get_AllowRemove() { }

	protected virtual bool get_IsSortedCore() { }

	private bool get_ItemTypeHasDefaultConstructor() { }

	public bool get_RaiseListChangedEvents() { }

	protected virtual ListSortDirection get_SortDirectionCore() { }

	protected virtual PropertyDescriptor get_SortPropertyCore() { }

	protected virtual bool get_SupportsChangeNotificationCore() { }

	protected virtual bool get_SupportsSearchingCore() { }

	protected virtual bool get_SupportsSortingCore() { }

	private void HookPropertyChanged(TContainer item) { }

	private void Initialize() { }

	protected override void InsertItem(int index, TContainer item) { }

	protected virtual void OnAddingNew(AddingNewEventArgs e) { }

	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	public void remove_AddingNew(AddingNewEventHandler value) { }

	public void remove_ListChanged(ListChangedEventHandler value) { }

	protected override void RemoveItem(int index) { }

	protected virtual void RemoveSortCore() { }

	public void ResetBindings() { }

	public void ResetItem(int position) { }

	public void set_AllowEdit(bool value) { }

	public void set_AllowNew(bool value) { }

	public void set_AllowRemove(bool value) { }

	public void set_RaiseListChangedEvents(bool value) { }

	protected override void SetItem(int index, TContainer item) { }

	private void System.ComponentModel.IBindingList.AddIndex(PropertyDescriptor prop) { }

	private object System.ComponentModel.IBindingList.AddNew() { }

	private void System.ComponentModel.IBindingList.ApplySort(PropertyDescriptor prop, ListSortDirection direction) { }

	private int System.ComponentModel.IBindingList.Find(PropertyDescriptor prop, object key) { }

	private bool System.ComponentModel.IBindingList.get_AllowEdit() { }

	private bool System.ComponentModel.IBindingList.get_AllowNew() { }

	private bool System.ComponentModel.IBindingList.get_AllowRemove() { }

	private bool System.ComponentModel.IBindingList.get_IsSorted() { }

	private ListSortDirection System.ComponentModel.IBindingList.get_SortDirection() { }

	private PropertyDescriptor System.ComponentModel.IBindingList.get_SortProperty() { }

	private bool System.ComponentModel.IBindingList.get_SupportsChangeNotification() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSearching() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSorting() { }

	private void System.ComponentModel.IBindingList.RemoveIndex(PropertyDescriptor prop) { }

	private void System.ComponentModel.IBindingList.RemoveSort() { }

	private bool System.ComponentModel.IRaiseItemChangedEvents.get_RaisesItemChangedEvents() { }

	private void UnhookPropertyChanged(TContainer item) { }

}

