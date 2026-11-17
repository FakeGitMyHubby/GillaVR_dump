namespace System.Linq.Expressions;

internal sealed class MethodCallExpression4 : MethodCallExpression, ICollection<KeyValuePair<K, V>>
{
	private object _arg0; //Field offset: 0x18
	private readonly Expression _arg1; //Field offset: 0x20
	private readonly Expression _arg2; //Field offset: 0x28
	private readonly Expression _arg3; //Field offset: 0x30

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public MethodCallExpression4(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

