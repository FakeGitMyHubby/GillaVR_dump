namespace System.Linq.Expressions;

public class ConditionalExpression : Expression
{
	private readonly Expression <Test>k__BackingField; //Field offset: 0x10
	private readonly Expression <IfTrue>k__BackingField; //Field offset: 0x18

	public Expression IfFalse
	{
		 get { } //Length: 12
	}

	public Expression IfTrue
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public Expression Test
	{
		 get { } //Length: 8
	}

	public override Type Type
	{
		 get { } //Length: 28
	}

	internal ConditionalExpression(Expression test, Expression ifTrue) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public Expression get_IfFalse() { }

	public Expression get_IfTrue() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Test() { }

	public override Type get_Type() { }

	internal virtual Expression GetFalse() { }

	internal static ConditionalExpression Make(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	public ConditionalExpression Update(Expression test, Expression ifTrue, Expression ifFalse) { }

}

