namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(TypeBinaryExpressionProxy))]
public sealed class TypeBinaryExpression : Expression
{
	[CompilerGenerated]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Type <TypeOperand>k__BackingField; //Field offset: 0x20

	public Expression Expression
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 48
	}

	public Type TypeOperand
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal TypeBinaryExpression(Expression expression, Type typeOperand, ExpressionType nodeType) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[CompilerGenerated]
	public Expression get_Expression() { }

	[CompilerGenerated]
	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	[CompilerGenerated]
	public Type get_TypeOperand() { }

	public TypeBinaryExpression Update(Expression expression) { }

}

