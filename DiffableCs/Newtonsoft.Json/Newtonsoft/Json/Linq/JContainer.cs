namespace Newtonsoft.Json.Linq;

public abstract class JContainer : JToken, T, KeyValuePair<__Il2CppInt32Enum, AccumulatedTiming<__Il2CppInt32Enum>>, T, KeyValuePair<__Il2CppInt32Enum, bool>, T, KeyValuePair<__Il2CppUInt32Enum, __Canon>, T, KeyValuePair<Stage, string>, T
{
	private sealed class <GetDescendants>d__36 : KeyValuePair<__Canon, Vector3>, T, KeyValuePair<__Canon, __Canon>, T, KeyValuePair<__Canon, __Il2CppInt32Enum>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private bool self; //Field offset: 0x24
		public bool <>3__self; //Field offset: 0x25
		public JContainer <>4__this; //Field offset: 0x28
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x30
		private JToken <o>5__3; //Field offset: 0x38
		private IEnumerator<JToken> <>7__wrap3; //Field offset: 0x40

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetDescendants>d__36(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct <ReadContentFromAsync>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonReader reader; //Field offset: 0x20
		public JContainer <>4__this; //Field offset: 0x28
		public JsonLoadSettings settings; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private IJsonLineInfo <lineInfo>5__2; //Field offset: 0x40
		private JContainer <parent>5__3; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteToAsync>d__0 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonWriter writer; //Field offset: 0x20
		public JConstructor <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public JsonConverter[] converters; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private int <i>5__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal ListChangedEventHandler _listChanged; //Field offset: 0x30
	internal AddingNewEventHandler _addingNew; //Field offset: 0x38
	internal NotifyCollectionChangedEventHandler _collectionChanged; //Field offset: 0x40
	private object _syncRoot; //Field offset: 0x48
	private bool _busy; //Field offset: 0x50

	public event AddingNewEventHandler AddingNew
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	public event ListChangedEventHandler ListChanged
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	protected abstract IList<JToken> ChildrenTokens
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 180
	}

	public override JToken First
	{
		 get { } //Length: 316
	}

	public override bool HasValues
	{
		 get { } //Length: 192
	}

	public override JToken Last
	{
		 get { } //Length: 316
	}

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item
	{
		 get { } //Length: 16
		 set { } //Length: 16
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
		 get { } //Length: 8
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 16
		 set { } //Length: 64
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
		 get { } //Length: 8
	}

	private ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		 get { } //Length: 8
	}

	private PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		 get { } //Length: 8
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

	internal JContainer() { }

	internal JContainer(JContainer other, JsonCloneSettings settings) { }

	public virtual void Add(object content) { }

	public void add_AddingNew(AddingNewEventHandler value) { }

	public void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	public void add_ListChanged(ListChangedEventHandler value) { }

	internal void AddAndSkipParentCheck(JToken token) { }

	public void AddFirst(object content) { }

	internal void CheckReentrancy() { }

	public override JEnumerable<JToken> Children() { }

	internal virtual void ClearItems() { }

	internal virtual bool ContainsItem(JToken item) { }

	internal bool ContentsEqual(JContainer container) { }

	internal int ContentsHashCode() { }

	internal virtual void CopyItemsTo(Array array, int arrayIndex) { }

	internal virtual IList<JToken> CreateChildrenCollection() { }

	internal static JToken CreateFromContent(object content) { }

	public JsonWriter CreateWriter() { }

	public IEnumerable<JToken> Descendants() { }

	public IEnumerable<JToken> DescendantsAndSelf() { }

	internal JToken EnsureParentToken(JToken item, bool skipParentCheck, bool copyAnnotations) { }

	private JToken EnsureValue(object value) { }

	protected abstract IList<JToken> get_ChildrenTokens() { }

	public int get_Count() { }

	public override JToken get_First() { }

	public override bool get_HasValues() { }

	public override JToken get_Last() { }

	internal IEnumerable<JToken> GetDescendants(bool self) { }

	internal virtual JToken GetItem(int index) { }

	internal abstract int IndexOfItem(JToken item) { }

	internal virtual bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	internal bool IsMultiContent(object content) { }

	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue) { }

	public void Merge(object content) { }

	public void Merge(object content, JsonMergeSettings settings) { }

	internal static void MergeEnumerableContent(JContainer target, IEnumerable content, JsonMergeSettings settings) { }

	internal abstract void MergeItem(object content, JsonMergeSettings settings) { }

	protected virtual void OnAddingNew(AddingNewEventArgs e) { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	internal void ReadContentFrom(JsonReader r, JsonLoadSettings settings) { }

	private Task ReadContentFromAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	private static JProperty ReadProperty(JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, JContainer parent) { }

	internal void ReadTokenFrom(JsonReader reader, JsonLoadSettings options) { }

	internal Task ReadTokenFromAsync(JsonReader reader, JsonLoadSettings options, CancellationToken cancellationToken = null) { }

	public void remove_AddingNew(AddingNewEventHandler value) { }

	public void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	public void remove_ListChanged(ListChangedEventHandler value) { }

	public void RemoveAll() { }

	internal virtual bool RemoveItem(JToken item) { }

	internal virtual void RemoveItemAt(int index) { }

	public void ReplaceAll(object content) { }

	internal virtual void ReplaceItem(JToken existing, JToken replacement) { }

	internal virtual void SetItem(int index, JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Add(JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Clear() { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Contains(JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.CopyTo(JToken[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Remove(JToken item) { }

	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.get_Item(int index) { }

	private int System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.IndexOf(JToken item) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Insert(int index, JToken item) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.set_Item(int index, JToken value) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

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

	internal bool TryAdd(object content) { }

	internal bool TryAddInternal(int index, object content, bool skipParentCheck, bool copyAnnotations) { }

	private void ValidateContent(object content) { }

	internal virtual void ValidateToken(JToken o, JToken existing) { }

	public override IEnumerable<U> Values() { }

}

