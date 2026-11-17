namespace System.Linq.Expressions;

internal class BlockN : BlockExpression
{
	private IReadOnlyList<Expression> _expressions; //Field offset: 0x10

	internal override int ExpressionCount
	{
		 get { } //Length: 160
	}

	internal BlockN(IReadOnlyList<Expression> expressions) { }

	internal override int get_ExpressionCount() { }

	internal override Expression GetExpression(int index) { }

	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

