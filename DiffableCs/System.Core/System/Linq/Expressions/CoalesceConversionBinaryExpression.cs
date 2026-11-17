namespace System.Linq.Expressions;

internal sealed class CoalesceConversionBinaryExpression : BinaryExpression
{
	private readonly LambdaExpression _conversion; //Field offset: 0x20

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 28
	}

	internal CoalesceConversionBinaryExpression(Expression left, Expression right, LambdaExpression conversion) { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	internal override LambdaExpression GetConversion() { }

}

