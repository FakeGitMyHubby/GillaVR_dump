namespace System.Linq.Expressions;

internal sealed class MethodCallExpression1 : MethodCallExpression, List<PropertyPathPart>
{
	private object _arg0; //Field offset: 0x18

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public MethodCallExpression1(MethodInfo method, Expression arg0) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

