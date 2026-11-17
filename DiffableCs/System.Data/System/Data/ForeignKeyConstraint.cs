namespace System.Data;

[DefaultProperty("ConstraintName")]
public class ForeignKeyConstraint : Constraint
{
	internal Rule _deleteRule; //Field offset: 0x38
	internal Rule _updateRule; //Field offset: 0x3C
	internal AcceptRejectRule _acceptRejectRule; //Field offset: 0x40
	private DataKey _childKey; //Field offset: 0x48
	private DataKey _parentKey; //Field offset: 0x50
	internal string _constraintName; //Field offset: 0x58
	internal string[] _parentColumnNames; //Field offset: 0x60
	internal string[] _childColumnNames; //Field offset: 0x68
	internal string _parentTableName; //Field offset: 0x70
	internal string _parentTableNamespace; //Field offset: 0x78

	[DefaultValue(0)]
	public virtual AcceptRejectRule AcceptRejectRule
	{
		 get { } //Length: 28
		 set { } //Length: 80
	}

	internal string[] ChildColumnNames
	{
		 get { } //Length: 12
	}

	internal DataKey ChildKey
	{
		 get { } //Length: 28
	}

	[ReadOnly(True)]
	public virtual DataColumn[] Columns
	{
		 get { } //Length: 32
	}

	[DefaultValue(1)]
	public virtual Rule DeleteRule
	{
		 get { } //Length: 28
		 set { } //Length: 80
	}

	internal string[] ParentColumnNames
	{
		 get { } //Length: 12
	}

	internal DataKey ParentKey
	{
		 get { } //Length: 28
	}

	[ReadOnly(True)]
	public virtual DataColumn[] RelatedColumns
	{
		 get { } //Length: 32
	}

	internal DataColumn[] RelatedColumnsReference
	{
		 get { } //Length: 28
	}

	[ReadOnly(True)]
	public virtual DataTable RelatedTable
	{
		 get { } //Length: 32
	}

	[ReadOnly(True)]
	public override DataTable Table
	{
		 get { } //Length: 32
	}

	[DefaultValue(1)]
	public virtual Rule UpdateRule
	{
		 get { } //Length: 28
		 set { } //Length: 80
	}

	public ForeignKeyConstraint(DataColumn[] parentColumns, DataColumn[] childColumns) { }

	public ForeignKeyConstraint(string constraintName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	[Browsable(False)]
	public ForeignKeyConstraint(string constraintName, string parentTableName, string[] parentColumnNames, string[] childColumnNames, AcceptRejectRule acceptRejectRule, Rule deleteRule, Rule updateRule) { }

	internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	internal override bool CanEnableConstraint() { }

	internal void CascadeCommit(DataRow row) { }

	internal void CascadeDelete(DataRow row) { }

	internal void CascadeRollback(DataRow row) { }

	internal void CascadeUpdate(DataRow row) { }

	internal override void CheckCanAddToCollection(ConstraintCollection constraints) { }

	internal void CheckCanClearParentTable(DataTable table) { }

	internal void CheckCanRemoveParentRow(DataRow row) { }

	internal void CheckCascade(DataRow row, DataRowAction action) { }

	internal override void CheckConstraint(DataRow childRow, DataRowAction action) { }

	internal override void CheckState() { }

	internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	internal ForeignKeyConstraint Clone(DataTable destination) { }

	internal override Constraint Clone(DataSet destination) { }

	internal override bool ContainsColumn(DataColumn column) { }

	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	public override bool Equals(object key) { }

	internal DataRelation FindParentRelation() { }

	public virtual AcceptRejectRule get_AcceptRejectRule() { }

	internal string[] get_ChildColumnNames() { }

	internal DataKey get_ChildKey() { }

	public virtual DataColumn[] get_Columns() { }

	public virtual Rule get_DeleteRule() { }

	internal string[] get_ParentColumnNames() { }

	internal DataKey get_ParentKey() { }

	public virtual DataColumn[] get_RelatedColumns() { }

	internal DataColumn[] get_RelatedColumnsReference() { }

	public virtual DataTable get_RelatedTable() { }

	public override DataTable get_Table() { }

	public virtual Rule get_UpdateRule() { }

	public override int GetHashCode() { }

	internal override bool IsConstraintViolated() { }

	internal bool IsKeyNull(object[] values) { }

	private void NonVirtualCheckState() { }

	public virtual void set_AcceptRejectRule(AcceptRejectRule value) { }

	public virtual void set_DeleteRule(Rule value) { }

	public virtual void set_UpdateRule(Rule value) { }

}

