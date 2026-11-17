namespace System.Data;

internal sealed class AggregateNode : ExpressionNode
{
	private readonly AggregateType _type; //Field offset: 0x18
	private readonly Aggregate _aggregate; //Field offset: 0x1C
	private readonly bool _local; //Field offset: 0x20
	private readonly string _relationName; //Field offset: 0x28
	private readonly string _columnName; //Field offset: 0x30
	private DataTable _childTable; //Field offset: 0x38
	private DataColumn _column; //Field offset: 0x40
	private DataRelation _relation; //Field offset: 0x48

	internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName) { }

	internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName, bool local, string relationName) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal static void Bind(DataRelation relation, List<DataColumn> list) { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] records) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

}

