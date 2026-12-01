namespace System.Linq.Expressions;

internal sealed class LogicalBinaryExpression : BinaryExpression
{
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x20

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 48
	}

	internal LogicalBinaryExpression(ExpressionType nodeType, Expression left, Expression right) { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

}

