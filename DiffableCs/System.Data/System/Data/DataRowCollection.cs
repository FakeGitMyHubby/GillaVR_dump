namespace System.Data;

[DefaultMember("Item")]
public sealed class DataRowCollection : InternalDataCollectionBase
{
	[DefaultMember("Item")]
	internal sealed class DataSetRelationCollection : DataRelationCollection
	{
		private readonly DataSet _dataSet; //Field offset: 0x38
		private readonly ArrayList _relations; //Field offset: 0x40
		private DataRelation[] _delayLoadingRelations; //Field offset: 0x48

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

		internal DataSetRelationCollection(DataSet dataSet) { }

		protected override void AddCore(DataRelation relation) { }

		public override void Clear() { }

		internal void FinishInitRelations() { }

		public override DataRelation get_Item(int index) { }

		public override DataRelation get_Item(string name) { }

		protected override ArrayList get_List() { }

		protected override DataSet GetDataSet() { }

		protected override void RemoveCore(DataRelation relation) { }

	}

	private readonly DataTable _table; //Field offset: 0x10
	private readonly DataRowTree _list; //Field offset: 0x18
	internal int _nullInList; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 80
	}

	public DataRow Item
	{
		 get { } //Length: 88
	}

	internal DataRowCollection(DataTable table) { }

	public void Add(DataRow row) { }

	internal DataRow AddWithColumnEvents(object[] values) { }

	internal void ArrayAdd(DataRow row) { }

	internal void ArrayClear() { }

	internal void ArrayInsert(DataRow row, int pos) { }

	internal void ArrayRemove(DataRow row) { }

	public override void CopyTo(Array ar, int index) { }

	public void CopyTo(DataRow[] array, int index) { }

	internal void DiffInsertAt(DataRow row, int pos) { }

	public override int get_Count() { }

	public DataRow get_Item(int index) { }

	public override IEnumerator GetEnumerator() { }

	public int IndexOf(DataRow row) { }

}

