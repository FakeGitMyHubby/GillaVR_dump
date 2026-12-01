namespace System.Linq.Expressions;

public sealed class UnaryExpression : Expression
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x18
	private readonly Expression <Operand>k__BackingField; //Field offset: 0x20
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x28

	public override bool CanReduce
	{
		 get { } //Length: 36
	}

	public bool IsLifted
	{
		 get { } //Length: 544
	}

	public bool IsLiftedToNull
	{
		 get { } //Length: 140
	}

	private bool IsPrefix
	{
		 get { } //Length: 68
	}

	public MethodInfo Method
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public Expression Operand
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	internal UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	private UnaryExpression FunctionalOp(Expression operand) { }

	public override bool get_CanReduce() { }

	public bool get_IsLifted() { }

	public bool get_IsLiftedToNull() { }

	private bool get_IsPrefix() { }

	public MethodInfo get_Method() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Operand() { }

	public sealed override Type get_Type() { }

	public override Expression Reduce() { }

	private Expression ReduceIndex() { }

	private Expression ReduceMember() { }

	private Expression ReduceVariable() { }

	public UnaryExpression Update(Expression operand) { }

}

