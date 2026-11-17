namespace System.Data;

[DefaultEvent("CollectionChanged")]
[DefaultMember("Item")]
[DefaultProperty("Table")]
public abstract class DataRelationCollection : InternalDataCollectionBase
{
	internal struct ColumnError
	{
		internal DataColumn _column; //Field offset: 0x0
		internal string _error; //Field offset: 0x8

	}

	[DefaultMember("Item")]
	internal sealed class DataTableRelationCollection : DataRelationCollection
	{
		private readonly DataTable _table; //Field offset: 0x38
		private readonly ArrayList _relations; //Field offset: 0x40
		private readonly bool _fParentCollection; //Field offset: 0x48
		[CompilerGenerated]
		private CollectionChangeEventHandler RelationPropertyChanged; //Field offset: 0x50

		internal event CollectionChangeEventHandler RelationPropertyChanged
		{
			[CompilerGenerated]
			 add { } //Length: 156
			[CompilerGenerated]
			 remove { } //Length: 156
		}

		public override DataRelation Item
		{
			 get { } //Length: 256
		}

		public override DataRelation Item
		{
			 get { } //Length: 236
		}

		protected override ArrayList List
		{
			 get { } //Length: 8
		}

		internal DataTableRelationCollection(DataTable table, bool fParentCollection) { }

		[CompilerGenerated]
		internal void add_RelationPropertyChanged(CollectionChangeEventHandler value) { }

		private void AddCache(DataRelation relation) { }

		protected override void AddCore(DataRelation relation) { }

		private void EnsureDataSet() { }

		public override DataRelation get_Item(int index) { }

		public override DataRelation get_Item(string name) { }

		protected override ArrayList get_List() { }

		protected override DataSet GetDataSet() { }

		[CompilerGenerated]
		internal void remove_RelationPropertyChanged(CollectionChangeEventHandler value) { }

		private void RemoveCache(DataRelation relation) { }

		protected override void RemoveCore(DataRelation relation) { }

	}

	private static int s_objectTypeCount; //Field offset: 0x0
	private DataRelation _inTransition; //Field offset: 0x10
	private int _defaultNameIndex; //Field offset: 0x18
	private CollectionChangeEventHandler _onCollectionChangedDelegate; //Field offset: 0x20
	private CollectionChangeEventHandler _onCollectionChangingDelegate; //Field offset: 0x28
	private readonly int _objectID; //Field offset: 0x30

	public event CollectionChangeEventHandler CollectionChanged
	{
		 add { } //Length: 264
		 remove { } //Length: 264
	}

	public abstract DataRelation Item
	{
		 get { } //Length: 0
	}

	public abstract DataRelation Item
	{
		 get { } //Length: 0
	}

	internal int ObjectID
	{
		 get { } //Length: 8
	}

	protected DataRelationCollection() { }

	public void Add(DataRelation relation) { }

	public void add_CollectionChanged(CollectionChangeEventHandler value) { }

	protected virtual void AddCore(DataRelation relation) { }

	internal string AssignName() { }

	public virtual void Clear() { }

	public virtual bool Contains(string name) { }

	public abstract DataRelation get_Item(int index) { }

	public abstract DataRelation get_Item(string name) { }

	internal int get_ObjectID() { }

	protected abstract DataSet GetDataSet() { }

	internal int InternalIndexOf(string name) { }

	private string MakeName(int index) { }

	protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	protected virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	internal void RegisterName(string name) { }

	public void Remove(DataRelation relation) { }

	public void remove_CollectionChanged(CollectionChangeEventHandler value) { }

	public void RemoveAt(int index) { }

	protected virtual void RemoveCore(DataRelation relation) { }

	internal void UnregisterName(string name) { }

}

