namespace System.Data;

internal sealed class NameNode : ExpressionNode
{
	internal string _name; //Field offset: 0x18
	internal bool _found; //Field offset: 0x20
	internal DataColumn _column; //Field offset: 0x28

	internal override bool IsSqlColumn
	{
		 get { } //Length: 24
	}

	internal NameNode(DataTable table, char[] text, int start, int pos) { }

	internal NameNode(DataTable table, string name) { }

	internal override void Bind(DataTable table, List<DataColumn> list) { }

	internal override bool DependsOn(DataColumn column) { }

	internal override object Eval() { }

	internal override object Eval(DataRow row, DataRowVersion version) { }

	internal override object Eval(int[] records) { }

	internal override bool get_IsSqlColumn() { }

	internal override bool HasLocalAggregate() { }

	internal override bool HasRemoteAggregate() { }

	internal override bool IsConstant() { }

	internal override bool IsTableConstant() { }

	internal override ExpressionNode Optimize() { }

	internal static string ParseName(char[] text, int start, int pos) { }

}

