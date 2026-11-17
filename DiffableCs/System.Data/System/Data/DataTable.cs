namespace System.Data;

[DefaultEvent("RowChanging")]
[DefaultProperty("TableName")]
[DesignTimeVisible(False)]
[ToolboxItem(False)]
[XmlSchemaProvider("GetDataTableSchema")]
public class DataTable : MarshalByValueComponent, Entry<ValueTuple<Type, ScopeTransitionType>, List<ClassAutoCleanup>>, T, Entry<ValueTuple<__Canon, float>, __Canon>, T, Entry<ValueTuple<__Canon, __Canon>, __Canon>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_DisableCaching>b__6_0() { }

	}

	internal struct RowDiffIdUsageSection
	{
		private DataTable _targetTable; //Field offset: 0x0

		internal void Prepare(DataTable table) { }

	}

	private static int s_objectTypeCount; //Field offset: 0x0
	private DataSet _dataSet; //Field offset: 0x20
	private DataView _defaultView; //Field offset: 0x28
	internal long _nextRowID; //Field offset: 0x30
	internal readonly DataRowCollection _rowCollection; //Field offset: 0x38
	internal readonly DataColumnCollection _columnCollection; //Field offset: 0x40
	private readonly ConstraintCollection _constraintCollection; //Field offset: 0x48
	private int _elementColumnCount; //Field offset: 0x50
	internal DataRelationCollection _parentRelationsCollection; //Field offset: 0x58
	internal DataRelationCollection _childRelationsCollection; //Field offset: 0x60
	internal readonly RecordManager _recordManager; //Field offset: 0x68
	internal readonly List<Index> _indexes; //Field offset: 0x70
	private List<Index> _shadowIndexes; //Field offset: 0x78
	private int _shadowCount; //Field offset: 0x80
	internal PropertyCollection _extendedProperties; //Field offset: 0x88
	private string _tableName; //Field offset: 0x90
	internal string _tableNamespace; //Field offset: 0x98
	private string _tablePrefix; //Field offset: 0xA0
	internal DataExpression _displayExpression; //Field offset: 0xA8
	internal bool _fNestedInDataset; //Field offset: 0xB0
	private CultureInfo _culture; //Field offset: 0xB8
	private bool _cultureUserSet; //Field offset: 0xC0
	private CompareInfo _compareInfo; //Field offset: 0xC8
	private CompareOptions _compareFlags; //Field offset: 0xD0
	private IFormatProvider _formatProvider; //Field offset: 0xD8
	private StringComparer _hashCodeProvider; //Field offset: 0xE0
	private bool _caseSensitive; //Field offset: 0xE8
	private bool _caseSensitiveUserSet; //Field offset: 0xE9
	internal string _encodedTableName; //Field offset: 0xF0
	internal DataColumn _xmlText; //Field offset: 0xF8
	internal DataColumn _colUnique; //Field offset: 0x100
	internal decimal _minOccurs; //Field offset: 0x108
	internal decimal _maxOccurs; //Field offset: 0x118
	internal bool _repeatableElement; //Field offset: 0x128
	private object _typeName; //Field offset: 0x130
	internal UniqueConstraint _primaryKey; //Field offset: 0x138
	internal IndexField[] _primaryIndex; //Field offset: 0x140
	private DataColumn[] _delayedSetPrimaryKey; //Field offset: 0x148
	private Index _loadIndex; //Field offset: 0x150
	private Index _loadIndexwithOriginalAdded; //Field offset: 0x158
	private Index _loadIndexwithCurrentDeleted; //Field offset: 0x160
	private int _suspendIndexEvents; //Field offset: 0x168
	private bool _inDataLoad; //Field offset: 0x16C
	private bool _schemaLoading; //Field offset: 0x16D
	private bool _enforceConstraints; //Field offset: 0x16E
	internal bool _suspendEnforceConstraints; //Field offset: 0x16F
	protected internal bool fInitInProgress; //Field offset: 0x170
	private bool _inLoad; //Field offset: 0x171
	internal bool _fInLoadDiffgram; //Field offset: 0x172
	private byte _isTypedDataTable; //Field offset: 0x173
	private DataRow[] _emptyDataRowArray; //Field offset: 0x178
	private PropertyDescriptorCollection _propertyDescriptorCollectionCache; //Field offset: 0x180
	private DataRelation[] _nestedParentRelations; //Field offset: 0x188
	internal List<DataColumn> _dependentColumns; //Field offset: 0x190
	private bool _mergingData; //Field offset: 0x198
	private DataRowChangeEventHandler _onRowChangedDelegate; //Field offset: 0x1A0
	private DataRowChangeEventHandler _onRowChangingDelegate; //Field offset: 0x1A8
	private DataRowChangeEventHandler _onRowDeletingDelegate; //Field offset: 0x1B0
	private DataRowChangeEventHandler _onRowDeletedDelegate; //Field offset: 0x1B8
	private DataColumnChangeEventHandler _onColumnChangedDelegate; //Field offset: 0x1C0
	private DataColumnChangeEventHandler _onColumnChangingDelegate; //Field offset: 0x1C8
	private DataTableClearEventHandler _onTableClearingDelegate; //Field offset: 0x1D0
	private DataTableClearEventHandler _onTableClearedDelegate; //Field offset: 0x1D8
	private DataTableNewRowEventHandler _onTableNewRowDelegate; //Field offset: 0x1E0
	private PropertyChangedEventHandler _onPropertyChangingDelegate; //Field offset: 0x1E8
	private EventHandler _onInitialized; //Field offset: 0x1F0
	private readonly DataRowBuilder _rowBuilder; //Field offset: 0x1F8
	internal readonly List<DataView> _delayedViews; //Field offset: 0x200
	private readonly List<DataViewListener> _dataViewListeners; //Field offset: 0x208
	internal Hashtable _rowDiffId; //Field offset: 0x210
	internal readonly ReaderWriterLockSlim _indexesLock; //Field offset: 0x218
	internal int _ukColumnPositionForInference; //Field offset: 0x220
	private SerializationFormat _remotingFormat; //Field offset: 0x224
	private readonly int _objectID; //Field offset: 0x228

	public event EventHandler Initialized
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	internal bool AreIndexEventsSuspended
	{
		 get { } //Length: 16
	}

	public bool CaseSensitive
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public DataRelationCollection ChildRelations
	{
		 get { } //Length: 124
	}

	[DesignerSerializationVisibility(2)]
	public DataColumnCollection Columns
	{
		 get { } //Length: 8
	}

	private CompareInfo CompareInfo
	{
		 get { } //Length: 80
	}

	[DesignerSerializationVisibility(2)]
	public ConstraintCollection Constraints
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public DataSet DataSet
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	public DataView DefaultView
	{
		 get { } //Length: 224
	}

	internal string DisplayExpressionInternal
	{
		 get { } //Length: 40
	}

	internal int ElementColumnCount
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	internal string EncodedTableName
	{
		 get { } //Length: 132
	}

	internal bool EnforceConstraints
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[Browsable(False)]
	public PropertyCollection ExtendedProperties
	{
		 get { } //Length: 112
	}

	internal IFormatProvider FormatProvider
	{
		 get { } //Length: 160
	}

	[Browsable(False)]
	public bool IsInitialized
	{
		 get { } //Length: 16
	}

	private bool IsTypedDataTable
	{
		 get { } //Length: 176
	}

	[DebuggerBrowsable(0)]
	internal List<Index> LiveIndexes
	{
		 get { } //Length: 172
	}

	public CultureInfo Locale
	{
		 get { } //Length: 8
		 set { } //Length: 1008
	}

	internal decimal MaxOccurs
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	internal bool MergingData
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DefaultValue(50)]
	public int MinimumCapacity
	{
		 get { } //Length: 24
		 set { } //Length: 40
	}

	internal decimal MinOccurs
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public string Namespace
	{
		 get { } //Length: 132
		 set { } //Length: 700
	}

	internal bool NeedColumnChangeEvents
	{
		 get { } //Length: 52
	}

	internal DataRelation[] NestedParentRelations
	{
		 get { } //Length: 8
	}

	internal int NestedParentsCount
	{
		 get { } //Length: 740
	}

	internal int ObjectID
	{
		 get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public DataRelationCollection ParentRelations
	{
		 get { } //Length: 124
	}

	[DefaultValue(null)]
	public string Prefix
	{
		 get { } //Length: 8
		 set { } //Length: 348
	}

	[TypeConverter(typeof(PrimaryKeyTypeConverter))]
	public DataColumn[] PrimaryKey
	{
		 get { } //Length: 156
		 set { } //Length: 1100
	}

	internal int RecordCapacity
	{
		 get { } //Length: 24
	}

	[DefaultValue(0)]
	public SerializationFormat RemotingFormat
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	internal Hashtable RowDiffId
	{
		 get { } //Length: 116
	}

	[Browsable(False)]
	public DataRowCollection Rows
	{
		 get { } //Length: 8
	}

	internal bool SchemaLoading
	{
		 get { } //Length: 8
	}

	internal bool SelfNested
	{
		 get { } //Length: 772
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public override ISite Site
	{
		 get { } //Length: 8
		 set { } //Length: 452
	}

	internal bool SuspendEnforceConstraints
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool System.ComponentModel.IListSource.ContainsListCollection
	{
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[RefreshProperties(1)]
	public string TableName
	{
		 get { } //Length: 8
		 set { } //Length: 1348
	}

	internal XmlQualifiedName TypeName
	{
		 get { } //Length: 148
		 set { } //Length: 16
	}

	internal int UKColumnPositionForInference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal DataColumn XmlText
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	public DataTable() { }

	public DataTable(string tableName) { }

	protected DataTable(SerializationInfo info, StreamingContext context) { }

	public void add_Initialized(EventHandler value) { }

	internal void AddDependentColumn(DataColumn expressionColumn) { }

	internal DataColumn AddForeignKey(DataColumn parentKey) { }

	internal void AddRow(DataRow row, int proposedID) { }

	internal DataColumn AddUniqueKey() { }

	internal DataColumn AddUniqueKey(int position) { }

	public virtual void BeginInit() { }

	internal void CacheNestedParent() { }

	internal void CascadeAll(DataRow row, DataRowAction action) { }

	internal void CheckCascadingNamespaceConflict(string realNamespace) { }

	private bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy) { }

	private bool CheckForClosureOnExpressionTables(List<DataTable> tableList) { }

	internal void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable) { }

	internal void CheckNamespaceValidityForNestedRelations(string realNamespace) { }

	internal void CheckNotModifying(DataRow row) { }

	internal void Clear(bool clearAll) { }

	public void Clear() { }

	public virtual DataTable Clone() { }

	internal DataTable Clone(DataSet cloneDS) { }

	private DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap) { }

	private DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns) { }

	internal void CommitRow(DataRow row) { }

	internal int Compare(string s1, string s2, CompareInfo comparer) { }

	internal int Compare(string s1, string s2) { }

	private void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	private DataRowState ConvertToRowState(BitArray bitStates, int bitIndex) { }

	internal DataRow CreateEmptyRow() { }

	protected virtual DataTable CreateInstance() { }

	private void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList) { }

	private void CreateTableList(DataTable currentTable, List<DataTable> tableList) { }

	internal void DeleteRow(DataRow row) { }

	internal void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	internal void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	internal void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	internal void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	internal void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	internal void DoRaiseNamespaceChange() { }

	internal void EnableConstraints() { }

	public virtual void EndInit() { }

	internal void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows) { }

	internal void EvaluateDependentExpressions(DataColumn column) { }

	internal void EvaluateExpressions() { }

	internal void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows) { }

	internal void EvaluateExpressions(DataColumn column) { }

	internal DataRow FindByIndex(Index ndx, object[] key) { }

	internal DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx) { }

	private DataRelation[] FindNestedParentRelations() { }

	internal string FormatSortString(IndexField[] indexDesc) { }

	internal void FreeRecord(ref int record) { }

	internal bool get_AreIndexEventsSuspended() { }

	public bool get_CaseSensitive() { }

	public DataRelationCollection get_ChildRelations() { }

	public DataColumnCollection get_Columns() { }

	private CompareInfo get_CompareInfo() { }

	public ConstraintCollection get_Constraints() { }

	public DataSet get_DataSet() { }

	public DataView get_DefaultView() { }

	internal string get_DisplayExpressionInternal() { }

	internal int get_ElementColumnCount() { }

	internal string get_EncodedTableName() { }

	internal bool get_EnforceConstraints() { }

	public PropertyCollection get_ExtendedProperties() { }

	internal IFormatProvider get_FormatProvider() { }

	public bool get_IsInitialized() { }

	private bool get_IsTypedDataTable() { }

	internal List<Index> get_LiveIndexes() { }

	public CultureInfo get_Locale() { }

	internal decimal get_MaxOccurs() { }

	internal bool get_MergingData() { }

	public int get_MinimumCapacity() { }

	internal decimal get_MinOccurs() { }

	public string get_Namespace() { }

	internal bool get_NeedColumnChangeEvents() { }

	internal DataRelation[] get_NestedParentRelations() { }

	internal int get_NestedParentsCount() { }

	internal int get_ObjectID() { }

	public DataRelationCollection get_ParentRelations() { }

	public string get_Prefix() { }

	public DataColumn[] get_PrimaryKey() { }

	internal int get_RecordCapacity() { }

	public SerializationFormat get_RemotingFormat() { }

	internal Hashtable get_RowDiffId() { }

	public DataRowCollection get_Rows() { }

	internal bool get_SchemaLoading() { }

	internal bool get_SelfNested() { }

	public override ISite get_Site() { }

	internal bool get_SuspendEnforceConstraints() { }

	public string get_TableName() { }

	internal XmlQualifiedName get_TypeName() { }

	internal int get_UKColumnPositionForInference() { }

	internal DataColumn get_XmlText() { }

	public static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet) { }

	internal Index GetIndex(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter) { }

	internal Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter) { }

	private string GetInheritedNamespace(List<DataTable> visitedTables) { }

	internal List<DataViewListener> GetListeners() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes) { }

	internal void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	protected virtual Type GetRowType() { }

	protected virtual XmlSchema GetSchema() { }

	internal int GetSpecialHashCode(string name) { }

	private DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable) { }

	internal int IndexOf(string s1, string s2) { }

	internal int[] InsertRecordToIndexes(DataRow row, DataRowVersion version) { }

	internal void InsertRow(DataRow row, long proposedID) { }

	internal void InsertRow(DataRow row, int proposedID, int pos) { }

	internal void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent) { }

	private bool IsEmptyXml(XmlReader reader) { }

	internal bool IsNamespaceInherited() { }

	internal bool IsSuffix(string s1, string s2) { }

	public void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	public void Merge(DataTable table) { }

	internal DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch) { }

	internal bool MoveToElement(XmlReader reader, int depth) { }

	internal DataRow NewEmptyRow() { }

	internal int NewRecord() { }

	internal int NewRecord(int sourceRecord) { }

	public DataRow NewRow() { }

	internal DataRow NewRow(int record) { }

	protected internal DataRow[] NewRowArray(int size) { }

	private void NewRowCreated(DataRow row) { }

	protected virtual DataRow NewRowFromBuilder(DataRowBuilder builder) { }

	internal int NewUninitializedRecord() { }

	private DataRow NewUninitializedRow() { }

	protected internal virtual void OnColumnChanged(DataColumnChangeEventArgs e) { }

	protected internal virtual void OnColumnChanging(DataColumnChangeEventArgs e) { }

	private void OnInitialized() { }

	protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	protected virtual void OnRemoveColumn(DataColumn column) { }

	internal void OnRemoveColumnInternal(DataColumn column) { }

	protected virtual void OnRowChanged(DataRowChangeEventArgs e) { }

	private DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	protected virtual void OnRowChanging(DataRowChangeEventArgs e) { }

	private DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	protected virtual void OnRowDeleted(DataRowChangeEventArgs e) { }

	protected virtual void OnRowDeleting(DataRowChangeEventArgs e) { }

	protected virtual void OnTableCleared(DataTableClearEventArgs e) { }

	protected virtual void OnTableClearing(DataTableClearEventArgs e) { }

	protected virtual void OnTableNewRow(DataTableNewRowEventArgs e) { }

	internal IndexField[] ParseSortString(string sortString) { }

	internal void RaisePropertyChanging(string name) { }

	private DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent) { }

	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	internal void ReadEndElement(XmlReader reader) { }

	internal void ReadXDRSchema(XmlReader reader) { }

	internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving) { }

	private void ReadXmlDiffgram(XmlReader reader) { }

	internal void ReadXmlSchema(XmlReader reader, bool denyResolving) { }

	protected virtual void ReadXmlSerializable(XmlReader reader) { }

	internal void ReadXSDSchema(XmlReader reader, bool denyResolving) { }

	internal void RecordChanged(int[] oldIndex, int[] newIndex) { }

	internal void RecordChanged(int record) { }

	internal void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState) { }

	internal void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2) { }

	public void remove_Initialized(EventHandler value) { }

	internal void RemoveDependentColumn(DataColumn expressionColumn) { }

	internal int[] RemoveRecordFromIndexes(DataRow row, DataRowVersion version) { }

	internal void RemoveRow(DataRow row, bool check) { }

	public virtual void Reset() { }

	private void ResetConstraints() { }

	internal void ResetIndexes() { }

	internal void ResetInternalIndexes(DataColumn column) { }

	private void RestoreConstraint(bool originalEnforceConstraint) { }

	internal void RestoreIndexEvents(bool forceReset) { }

	private void RestoreShadowIndexes() { }

	internal void RollbackRow(DataRow row) { }

	internal void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	private void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	internal void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	internal void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	internal void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	public void set_CaseSensitive(bool value) { }

	internal void set_ElementColumnCount(int value) { }

	internal void set_EnforceConstraints(bool value) { }

	public void set_Locale(CultureInfo value) { }

	internal void set_MaxOccurs(decimal value) { }

	internal void set_MergingData(bool value) { }

	public void set_MinimumCapacity(int value) { }

	internal void set_MinOccurs(decimal value) { }

	public void set_Namespace(string value) { }

	public void set_Prefix(string value) { }

	public void set_PrimaryKey(DataColumn[] value) { }

	public void set_RemotingFormat(SerializationFormat value) { }

	public override void set_Site(ISite value) { }

	internal void set_SuspendEnforceConstraints(bool value) { }

	public void set_TableName(string value) { }

	internal void set_TypeName(XmlQualifiedName value) { }

	internal void set_UKColumnPositionForInference(int value) { }

	internal void set_XmlText(DataColumn value) { }

	internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes) { }

	internal void SetDataSet(DataSet dataSet) { }

	internal void SetKeyValues(DataKey key, object[] keyValues, int record) { }

	internal bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes) { }

	private void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action) { }

	internal void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = null, bool isInMerge = null, bool fireEvent = null, bool suppressEnsurePropertyChanged = null) { }

	private void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException) { }

	internal void SetOldRecord(DataRow row, int proposedRecord) { }

	private void SetShadowIndexes() { }

	internal void ShadowIndexCopy() { }

	internal bool ShouldSerializeCaseSensitive() { }

	internal bool ShouldSerializeLocale() { }

	internal void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, object newValue) { }

	internal void SuspendIndexEvents() { }

	private bool System.ComponentModel.IListSource.get_ContainsListCollection() { }

	private IList System.ComponentModel.IListSource.GetList() { }

	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	public override string ToString() { }

	internal void UpdatePropertyDescriptorCollectionCache() { }

	internal bool UpdatingCurrent(DataRow row, DataRowAction action) { }

	public void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy) { }

	public void WriteXmlSchema(XmlWriter writer, bool writeHierarchy) { }

}

