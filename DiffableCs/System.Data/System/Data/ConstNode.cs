namespace System.Data;

internal sealed class ConstNode : ExpressionNode
{
	internal readonly object _val; //Field offset: 0x18

	internal ConstNode(DataTable table, ValueType type, object constant) { }

	internal ConstNode(DataTable table, ValueType type, object constant, bool fParseQuotes) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] recordNos) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

	private object SmallestDecimal(object constant) { }

	private object SmallestNumeric(object constant) { }

}

