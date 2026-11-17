namespace System.Data;

internal sealed class UnaryNode : ExpressionNode
{
	internal readonly int _op; //Field offset: 0x18
	internal ExpressionNode _right; //Field offset: 0x20

	internal UnaryNode(DataTable table, int op, ExpressionNode right) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] recordNos) { }

	private object EvalUnaryOp(int op, object vl) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

}

