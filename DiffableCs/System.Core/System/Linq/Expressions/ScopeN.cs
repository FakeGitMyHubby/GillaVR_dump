namespace System.Linq.Expressions;

internal class ScopeN : ScopeExpression
{
	private IReadOnlyList<Expression> _body; //Field offset: 0x18

	protected IReadOnlyList<Expression> Body
	{
		 get { } //Length: 8
	}

	internal override int ExpressionCount
	{
		 get { } //Length: 160
	}

	internal ScopeN(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> body) { }

	protected IReadOnlyList<Expression> get_Body() { }

	internal override int get_ExpressionCount() { }

	internal override Expression GetExpression(int index) { }

	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

