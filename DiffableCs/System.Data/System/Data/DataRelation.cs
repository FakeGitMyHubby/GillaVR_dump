namespace System.Data;

[DefaultProperty("RelationName")]
[TypeConverter(typeof(RelationshipConverter))]
public class DataRelation
{
	private static int s_objectTypeCount; //Field offset: 0x0
	private DataSet _dataSet; //Field offset: 0x10
	internal PropertyCollection _extendedProperties; //Field offset: 0x18
	internal string _relationName; //Field offset: 0x20
	private DataKey _childKey; //Field offset: 0x28
	private DataKey _parentKey; //Field offset: 0x30
	private UniqueConstraint _parentKeyConstraint; //Field offset: 0x38
	private ForeignKeyConstraint _childKeyConstraint; //Field offset: 0x40
	internal string[] _parentColumnNames; //Field offset: 0x48
	internal string[] _childColumnNames; //Field offset: 0x50
	internal string _parentTableName; //Field offset: 0x58
	internal string _childTableName; //Field offset: 0x60
	internal string _parentTableNamespace; //Field offset: 0x68
	internal string _childTableNamespace; //Field offset: 0x70
	internal bool _nested; //Field offset: 0x78
	internal bool _createConstraints; //Field offset: 0x79
	private bool _checkMultipleNested; //Field offset: 0x7A
	private readonly int _objectID; //Field offset: 0x7C
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanging; //Field offset: 0x80

	internal bool CheckMultipleNested
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string[] ChildColumnNames
	{
		 get { } //Length: 8
	}

	public virtual DataColumn[] ChildColumns
	{
		 get { } //Length: 24
	}

	internal DataColumn[] ChildColumnsReference
	{
		 get { } //Length: 24
	}

	internal DataKey ChildKey
	{
		 get { } //Length: 24
	}

	public virtual ForeignKeyConstraint ChildKeyConstraint
	{
		 get { } //Length: 24
	}

	public virtual DataTable ChildTable
	{
		 get { } //Length: 24
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public virtual DataSet DataSet
	{
		 get { } //Length: 24
	}

	[Browsable(False)]
	public PropertyCollection ExtendedProperties
	{
		 get { } //Length: 112
	}

	[DefaultValue(False)]
	public virtual bool Nested
	{
		 get { } //Length: 24
		 set { } //Length: 4188
	}

	internal int ObjectID
	{
		 get { } //Length: 8
	}

	internal string[] ParentColumnNames
	{
		 get { } //Length: 8
	}

	public virtual DataColumn[] ParentColumns
	{
		 get { } //Length: 24
	}

	internal DataColumn[] ParentColumnsReference
	{
		 get { } //Length: 8
	}

	internal DataKey ParentKey
	{
		 get { } //Length: 24
	}

	public virtual UniqueConstraint ParentKeyConstraint
	{
		 get { } //Length: 24
	}

	public virtual DataTable ParentTable
	{
		 get { } //Length: 24
	}

	[DefaultValue(null)]
	public virtual string RelationName
	{
		 get { } //Length: 24
	}

	public DataRelation(string relationName, DataColumn parentColumn, DataColumn childColumn, bool createConstraints) { }

	public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	[Browsable(False)]
	public DataRelation(string relationName, string parentTableName, string childTableName, string[] parentColumnNames, string[] childColumnNames, bool nested) { }

	[Browsable(False)]
	public DataRelation(string relationName, string parentTableName, string parentTableNamespace, string childTableName, string childTableNamespace, string[] parentColumnNames, string[] childColumnNames, bool nested) { }

	internal void CheckNamespaceValidityForNestedRelations(string ns) { }

	internal void CheckNestedRelations() { }

	internal void CheckState() { }

	protected void CheckStateForProperty() { }

	internal DataRelation Clone(DataSet destination) { }

	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	internal bool get_CheckMultipleNested() { }

	internal string[] get_ChildColumnNames() { }

	public virtual DataColumn[] get_ChildColumns() { }

	internal DataColumn[] get_ChildColumnsReference() { }

	internal DataKey get_ChildKey() { }

	public virtual ForeignKeyConstraint get_ChildKeyConstraint() { }

	public virtual DataTable get_ChildTable() { }

	public virtual DataSet get_DataSet() { }

	public PropertyCollection get_ExtendedProperties() { }

	public virtual bool get_Nested() { }

	internal int get_ObjectID() { }

	internal string[] get_ParentColumnNames() { }

	public virtual DataColumn[] get_ParentColumns() { }

	internal DataColumn[] get_ParentColumnsReference() { }

	internal DataKey get_ParentKey() { }

	public virtual UniqueConstraint get_ParentKeyConstraint() { }

	public virtual DataTable get_ParentTable() { }

	public virtual string get_RelationName() { }

	internal static DataRow[] GetChildRows(DataKey parentKey, DataKey childKey, DataRow parentRow, DataRowVersion version) { }

	internal static DataRow GetParentRow(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	internal static DataRow[] GetParentRows(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	private bool IsAutoGenerated(DataColumn col) { }

	private static bool IsKeyNull(object[] values) { }

	protected internal void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	protected internal void RaisePropertyChanging(string name) { }

	internal void set_CheckMultipleNested(bool value) { }

	public virtual void set_Nested(bool value) { }

	internal void SetChildKeyConstraint(ForeignKeyConstraint value) { }

	internal void SetDataSet(DataSet dataSet) { }

	internal void SetParentKeyConstraint(UniqueConstraint value) { }

	public override string ToString() { }

	internal void ValidateMultipleNestedRelations() { }

}

