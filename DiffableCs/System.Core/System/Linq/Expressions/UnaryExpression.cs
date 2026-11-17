namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(UnaryExpressionProxy))]
public sealed class UnaryExpression : Expression
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Expression <Operand>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Expression Operand
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	private UnaryExpression FunctionalOp(Expression operand) { }

	public override bool get_CanReduce() { }

	public bool get_IsLifted() { }

	public bool get_IsLiftedToNull() { }

	private bool get_IsPrefix() { }

	[CompilerGenerated]
	public MethodInfo get_Method() { }

	[CompilerGenerated]
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public Expression get_Operand() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	public override Expression Reduce() { }

	private Expression ReduceIndex() { }

	private Expression ReduceMember() { }

	private Expression ReduceVariable() { }

	public UnaryExpression Update(Expression operand) { }

}

