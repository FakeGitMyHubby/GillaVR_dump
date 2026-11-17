namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(DefaultExpressionProxy))]
public sealed class DefaultExpression : Expression
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal DefaultExpression(Type type) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

}

