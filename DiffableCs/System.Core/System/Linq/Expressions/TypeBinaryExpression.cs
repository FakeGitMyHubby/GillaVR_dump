namespace System.Linq.Expressions;

public sealed class TypeBinaryExpression : Expression
{
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x10
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18
	private readonly Type <TypeOperand>k__BackingField; //Field offset: 0x20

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
		 get { } //Length: 48
	}

	public Type TypeOperand
	{
		 get { } //Length: 8
	}

	internal TypeBinaryExpression(Expression expression, Type typeOperand, ExpressionType nodeType) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public Expression get_Expression() { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	public Type get_TypeOperand() { }

	public TypeBinaryExpression Update(Expression expression) { }

}

