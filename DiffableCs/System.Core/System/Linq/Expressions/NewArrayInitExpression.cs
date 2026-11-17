namespace System.Linq.Expressions;

internal sealed class NewArrayInitExpression : NewArrayExpression
{

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	internal NewArrayInitExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	public sealed override ExpressionType get_NodeType() { }

}

