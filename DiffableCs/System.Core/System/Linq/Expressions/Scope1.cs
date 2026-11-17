namespace System.Linq.Expressions;

internal sealed class Scope1 : ScopeExpression
{
	private object _body; //Field offset: 0x18

	internal override int ExpressionCount
	{
		 get { } //Length: 8
	}

	internal Scope1(IReadOnlyList<ParameterExpression> variables, Expression body) { }

	private Scope1(IReadOnlyList<ParameterExpression> variables, object body) { }

	internal override int get_ExpressionCount() { }

	internal override Expression GetExpression(int index) { }

	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

