namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(InvocationExpressionProxy))]
public class InvocationExpression : Expression, ICollection<TItem>
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18

	[ExcludeFromCodeCoverage]
	public virtual int ArgumentCount
	{
		 get { } //Length: 40
	}

	public Expression Expression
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
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal InvocationExpression(Expression expression, Type returnType) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public virtual int get_ArgumentCount() { }

	[CompilerGenerated]
	public Expression get_Expression() { }

	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	[ExcludeFromCodeCoverage]
	public virtual Expression GetArgument(int index) { }

	[ExcludeFromCodeCoverage]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

