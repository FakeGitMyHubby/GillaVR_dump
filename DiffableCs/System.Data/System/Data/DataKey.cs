namespace System.Data;

[IsReadOnly]
internal struct DataKey
{
	private readonly DataColumn[] _columns; //Field offset: 0x0

	internal DataColumn[] ColumnsReference
	{
		 get { } //Length: 8
	}

	internal bool HasValue
	{
		 get { } //Length: 16
	}

	internal DataTable Table
	{
		 get { } //Length: 48
	}

	internal DataKey(DataColumn[] columns, bool copyColumns) { }

	internal void CheckState() { }

	internal bool ColumnsEqual(DataKey key) { }

	internal static bool ColumnsEqual(DataColumn[] column1, DataColumn[] column2) { }

	internal bool ContainsColumn(DataColumn column) { }

	public override bool Equals(object value) { }

	internal bool Equals(DataKey value) { }

	internal DataColumn[] get_ColumnsReference() { }

	internal bool get_HasValue() { }

	internal DataTable get_Table() { }

	internal string[] GetColumnNames() { }

	public override int GetHashCode() { }

	internal IndexField[] GetIndexDesc() { }

	internal object[] GetKeyValues(int record) { }

	internal Index GetSortIndex() { }

	internal Index GetSortIndex(DataViewRowState recordStates) { }

	internal bool RecordsEqual(int record1, int record2) { }

	internal DataColumn[] ToArray() { }

}

