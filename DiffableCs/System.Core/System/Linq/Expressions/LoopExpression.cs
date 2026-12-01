namespace System.Linq.Expressions;

public sealed class LoopExpression : Expression
{
	private readonly Expression <Body>k__BackingField; //Field offset: 0x10
	private readonly LabelTarget <BreakLabel>k__BackingField; //Field offset: 0x18
	private readonly LabelTarget <ContinueLabel>k__BackingField; //Field offset: 0x20

	public Expression Body
	{
		 get { } //Length: 8
	}

	public LabelTarget BreakLabel
	{
		 get { } //Length: 8
	}

	public LabelTarget ContinueLabel
	{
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

	public Expression get_Body() { }

	public LabelTarget get_BreakLabel() { }

	public LabelTarget get_ContinueLabel() { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body) { }

}

