namespace System.Data;

internal class BinaryNode : ExpressionNode
{
	private sealed class DataViewSettingsEnumerator : LifecycleScopeWithContext<TInitDelegate>
	{
		private DataViewSettingCollection _dataViewSettings; //Field offset: 0x10
		private IEnumerator _tableEnumerator; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 272
		}

		public DataViewSettingsEnumerator(DataViewManager dvm) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	internal int _op; //Field offset: 0x18
	internal ExpressionNode _left; //Field offset: 0x20
	internal ExpressionNode _right; //Field offset: 0x28

	internal BinaryNode(DataTable table, int op, ExpressionNode left, ExpressionNode right) { }

	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op, CompareInfo comparer) { }

	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] recordNos) { }

	private static object Eval(ExpressionNode expr, DataRow row, DataRowVersion version, int[] recordNos) { }

	private object EvalBinaryOp(int op, ExpressionNode left, ExpressionNode right, DataRow row, DataRowVersion version, int[] recordNos) { }

	private DataTypePrecedence GetPrecedence(StorageType storageType) { }

	private static StorageType GetPrecedenceType(DataTypePrecedence code) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	private bool IsMixed(StorageType left, StorageType right) { }

	private bool IsMixedSql(StorageType left, StorageType right) { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

	internal StorageType ResultSqlType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	internal StorageType ResultType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	internal void SetTypeMismatchError(int op, Type left, Type right) { }

	private int SqlResultType(int typeCode) { }

}

