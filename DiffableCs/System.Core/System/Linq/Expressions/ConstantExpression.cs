namespace System.Linq.Expressions;

public class ConstantExpression : Expression
{
	private readonly object <Value>k__BackingField; //Field offset: 0x10

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public override Type Type
	{
		 get { } //Length: 60
	}

	public object Value
	{
		 get { } //Length: 8
	}

	internal ConstantExpression(object value) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public sealed override ExpressionType get_NodeType() { }

	public override Type get_Type() { }

	public object get_Value() { }

}

