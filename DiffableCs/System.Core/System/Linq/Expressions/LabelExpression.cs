namespace System.Linq.Expressions;

public sealed class LabelExpression : Expression
{
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x10
	private readonly Expression <DefaultValue>k__BackingField; //Field offset: 0x18

	public Expression DefaultValue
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
		 get { } //Length: 24
	}

	internal LabelExpression(LabelTarget label, Expression defaultValue) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public Expression get_DefaultValue() { }

	public sealed override ExpressionType get_NodeType() { }

	public LabelTarget get_Target() { }

	public sealed override Type get_Type() { }

	public LabelExpression Update(LabelTarget target, Expression defaultValue) { }

}

