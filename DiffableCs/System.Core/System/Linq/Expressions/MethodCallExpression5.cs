namespace System.Linq.Expressions;

internal sealed class MethodCallExpression5 : MethodCallExpression, List<PurchasePriceAmount>
{
	private object _arg0; //Field offset: 0x18
	private readonly Expression _arg1; //Field offset: 0x20
	private readonly Expression _arg2; //Field offset: 0x28
	private readonly Expression _arg3; //Field offset: 0x30
	private readonly Expression _arg4; //Field offset: 0x38

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public MethodCallExpression5(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

