namespace System.Linq.Expressions;

internal class SimpleBinaryExpression : BinaryExpression
{
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x20
	private readonly Type <Type>k__BackingField; //Field offset: 0x28

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	internal SimpleBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type) { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

}

