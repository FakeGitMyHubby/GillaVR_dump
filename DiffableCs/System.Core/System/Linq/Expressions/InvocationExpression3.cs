namespace System.Linq.Expressions;

internal sealed class InvocationExpression3 : InvocationExpression
{
	private object _arg0; //Field offset: 0x20
	private readonly Expression _arg1; //Field offset: 0x28
	private readonly Expression _arg2; //Field offset: 0x30

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public InvocationExpression3(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

