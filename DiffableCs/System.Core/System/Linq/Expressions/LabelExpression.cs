namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LabelExpressionProxy))]
public sealed class LabelExpression : Expression
{
	[CompilerGenerated]
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <DefaultValue>k__BackingField; //Field offset: 0x18

	public Expression DefaultValue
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
		 get { } //Length: 24
	}

	internal LabelExpression(LabelTarget label, Expression defaultValue) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[CompilerGenerated]
	public Expression get_DefaultValue() { }

	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public LabelTarget get_Target() { }

	public sealed override Type get_Type() { }

	public LabelExpression Update(LabelTarget target, Expression defaultValue) { }

}

