namespace System.Linq.Expressions;

public sealed class GotoExpression : Expression
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	private readonly Expression <Value>k__BackingField; //Field offset: 0x18
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x20
	private readonly GotoExpressionKind <Kind>k__BackingField; //Field offset: 0x28

	public GotoExpressionKind Kind
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public LabelTarget Target
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	public Expression Value
	{
		 get { } //Length: 8
	}

	internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public GotoExpressionKind get_Kind() { }

	public sealed override ExpressionType get_NodeType() { }

	public LabelTarget get_Target() { }

	public sealed override Type get_Type() { }

	public Expression get_Value() { }

	public GotoExpression Update(LabelTarget target, Expression value) { }

}

