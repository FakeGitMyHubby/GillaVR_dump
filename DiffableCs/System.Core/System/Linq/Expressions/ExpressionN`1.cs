namespace System.Linq.Expressions;

internal class ExpressionN`1
{
	private IReadOnlyList<ParameterExpression> _parameters; //Field offset: 0x0

	internal override int ParameterCount
	{
		 get { } //Length: 160
	}

	public ExpressionN`1(Expression body, IReadOnlyList<ParameterExpression> parameters) { }

	internal override int get_ParameterCount() { }

	internal override ParameterExpression GetParameter(int index) { }

	internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

