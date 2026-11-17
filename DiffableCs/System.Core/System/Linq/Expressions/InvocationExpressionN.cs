namespace System.Linq.Expressions;

internal sealed class InvocationExpressionN : InvocationExpression
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x20

	public override int ArgumentCount
	{
		 get { } //Length: 160
	}

	public InvocationExpressionN(Expression lambda, IReadOnlyList<Expression> arguments, Type returnType) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

