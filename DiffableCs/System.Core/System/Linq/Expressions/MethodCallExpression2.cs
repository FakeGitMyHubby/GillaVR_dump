namespace System.Linq.Expressions;

internal sealed class MethodCallExpression2 : MethodCallExpression, ICollection<KeyValuePair<TKey, TValue>>
{
	private object _arg0; //Field offset: 0x18
	private readonly Expression _arg1; //Field offset: 0x20

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public MethodCallExpression2(MethodInfo method, Expression arg0, Expression arg1) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

