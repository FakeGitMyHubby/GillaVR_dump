namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LoopExpressionProxy))]
public sealed class LoopExpression : Expression
{
	[CompilerGenerated]
	private readonly Expression <Body>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LabelTarget <BreakLabel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LabelTarget <ContinueLabel>k__BackingField; //Field offset: 0x20

	public Expression Body
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LabelTarget BreakLabel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LabelTarget ContinueLabel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 64
	}

	internal LoopExpression(Expression body, LabelTarget break, LabelTarget continue) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[CompilerGenerated]
	public Expression get_Body() { }

	[CompilerGenerated]
	public LabelTarget get_BreakLabel() { }

	[CompilerGenerated]
	public LabelTarget get_ContinueLabel() { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body) { }

}

