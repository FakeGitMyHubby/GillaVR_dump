namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ConstantExpressionProxy))]
public class ConstantExpression : Expression
{
	[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ConstantExpression(object value) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public sealed override ExpressionType get_NodeType() { }

	public override Type get_Type() { }

	[CompilerGenerated]
	public object get_Value() { }

}

