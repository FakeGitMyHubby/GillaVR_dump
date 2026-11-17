namespace System.Data;

internal sealed class FunctionNode : ExpressionNode
{
	private static readonly Function[] s_funcs; //Field offset: 0x0
	internal readonly string _name; //Field offset: 0x18
	internal readonly int _info; //Field offset: 0x20
	internal int _argumentCount; //Field offset: 0x24
	internal ExpressionNode[] _arguments; //Field offset: 0x28
	[Nullable(2)]
	private readonly TypeLimiter _capturedLimiter; //Field offset: 0x30

	internal FunctionId Aggregate
	{
		 get { } //Length: 156
	}

	internal bool IsAggregate
	{
		 get { } //Length: 560
	}

	private static FunctionNode() { }

	internal FunctionNode(DataTable table, string name) { }

	internal void AddArgument(ExpressionNode argument) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal void Check() { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] recordNos) { }

	private object EvalFunction(FunctionId id, object[] argumentValues, DataRow row, DataRowVersion version) { }

	internal FunctionId get_Aggregate() { }

	internal bool get_IsAggregate() { }

	private Type GetDataType(ExpressionNode node) { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

}

