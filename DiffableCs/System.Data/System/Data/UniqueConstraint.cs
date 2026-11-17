namespace System.Data;

[DefaultProperty("ConstraintName")]
public class UniqueConstraint : Constraint
{
	private DataKey _key; //Field offset: 0x38
	private Index _constraintIndex; //Field offset: 0x40
	internal bool _bPrimaryKey; //Field offset: 0x48
	internal string _constraintName; //Field offset: 0x50
	internal string[] _columnNames; //Field offset: 0x58

	internal string[] ColumnNames
	{
		 get { } //Length: 12
	}

	[ReadOnly(True)]
	public virtual DataColumn[] Columns
	{
		 get { } //Length: 12
	}

	internal DataColumn[] ColumnsReference
	{
		 get { } //Length: 8
	}

	internal Index ConstraintIndex
	{
		 get { } //Length: 8
	}

	internal override bool InCollection
	{
		 set { } //Length: 76
	}

	public bool IsPrimaryKey
	{
		 get { } //Length: 68
	}

	internal DataKey Key
	{
		 get { } //Length: 8
	}

	[ReadOnly(True)]
	public override DataTable Table
	{
		 get { } //Length: 52
	}

	public UniqueConstraint(DataColumn column) { }

	public UniqueConstraint(string name, DataColumn[] columns) { }

	public UniqueConstraint(DataColumn[] columns) { }

	[Browsable(False)]
	public UniqueConstraint(string name, string[] columnNames, bool isPrimaryKey) { }

	public UniqueConstraint(string name, DataColumn[] columns, bool isPrimaryKey) { }

	internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	internal override bool CanEnableConstraint() { }

	internal override void CheckCanAddToCollection(ConstraintCollection constraints) { }

	internal override void CheckConstraint(DataRow row, DataRowAction action) { }

	internal override void CheckState() { }

	internal override Constraint Clone(DataSet destination) { }

	internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	internal UniqueConstraint Clone(DataTable table) { }

	internal void ConstraintIndexClear() { }

	internal void ConstraintIndexInitialize() { }

	internal override bool ContainsColumn(DataColumn column) { }

	private void Create(string constraintName, DataColumn[] columns) { }

	public override bool Equals(object key2) { }

	internal string[] get_ColumnNames() { }

	public virtual DataColumn[] get_Columns() { }

	internal DataColumn[] get_ColumnsReference() { }

	internal Index get_ConstraintIndex() { }

	public bool get_IsPrimaryKey() { }

	internal DataKey get_Key() { }

	public override DataTable get_Table() { }

	public override int GetHashCode() { }

	internal override bool IsConstraintViolated() { }

	private void NonVirtualCheckState() { }

	internal override void set_InCollection(bool value) { }

}

