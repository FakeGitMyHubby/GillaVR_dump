namespace System.Data;

internal sealed class LookupNode : ExpressionNode
{
	private readonly string _relationName; //Field offset: 0x18
	private readonly string _columnName; //Field offset: 0x20
	private DataColumn _column; //Field offset: 0x28
	private DataRelation _relation; //Field offset: 0x30

	internal LookupNode(DataTable table, string columnName, string relationName) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] recordNos) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

}

