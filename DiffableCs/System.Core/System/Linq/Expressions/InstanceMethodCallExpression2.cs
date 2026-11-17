namespace System.Linq.Expressions;

internal sealed class InstanceMethodCallExpression2 : InstanceMethodCallExpression, ICollection<NetSyncSession>
{
	private object _arg0; //Field offset: 0x20
	private readonly Expression _arg1; //Field offset: 0x28

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public InstanceMethodCallExpression2(MethodInfo method, Expression instance, Expression arg0, Expression arg1) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

