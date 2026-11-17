namespace System.Linq.Expressions;

internal sealed class Block3 : BlockExpression
{
	private object _arg0; //Field offset: 0x10
	private readonly Expression _arg1; //Field offset: 0x18
	private readonly Expression _arg2; //Field offset: 0x20

	internal override int ExpressionCount
	{
		 get { } //Length: 8
	}

	internal Block3(Expression arg0, Expression arg1, Expression arg2) { }

	internal override int get_ExpressionCount() { }

	internal override Expression GetExpression(int index) { }

	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

