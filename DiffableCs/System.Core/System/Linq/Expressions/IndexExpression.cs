namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(IndexExpressionProxy))]
public sealed class IndexExpression : Expression, T
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Expression <Object>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PropertyInfo <Indexer>k__BackingField; //Field offset: 0x20

	public int ArgumentCount
	{
		 get { } //Length: 160
	}

	public PropertyInfo Indexer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public Expression Object
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 100
	}

	internal IndexExpression(Expression instance, PropertyInfo indexer, IReadOnlyList<Expression> arguments) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public int get_ArgumentCount() { }

	[CompilerGenerated]
	public PropertyInfo get_Indexer() { }

	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public Expression get_Object() { }

	public sealed override Type get_Type() { }

	public Expression GetArgument(int index) { }

	internal Expression Rewrite(Expression instance, Expression[] arguments) { }

}

