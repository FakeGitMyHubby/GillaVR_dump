namespace System.Linq.Expressions;

public class InvocationExpression : Expression, T
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18

	public virtual int ArgumentCount
	{
		 get { } //Length: 40
	}

	public Expression Expression
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	internal InvocationExpression(Expression expression, Type returnType) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public virtual int get_ArgumentCount() { }

	public Expression get_Expression() { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	public virtual Expression GetArgument(int index) { }

	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

