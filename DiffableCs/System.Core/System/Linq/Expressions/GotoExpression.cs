namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(GotoExpressionProxy))]
public sealed class GotoExpression : Expression
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <Value>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly GotoExpressionKind <Kind>k__BackingField; //Field offset: 0x28

	public GotoExpressionKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public LabelTarget Target
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Expression Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[CompilerGenerated]
	public GotoExpressionKind get_Kind() { }

	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public LabelTarget get_Target() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	[CompilerGenerated]
	public Expression get_Value() { }

	public GotoExpression Update(LabelTarget target, Expression value) { }

}

