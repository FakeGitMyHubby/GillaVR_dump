namespace System.Linq.Expressions;

public sealed class IndexExpression : Expression, List<Polygon>
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x10
	private readonly Expression <Object>k__BackingField; //Field offset: 0x18
	private readonly PropertyInfo <Indexer>k__BackingField; //Field offset: 0x20

	public int ArgumentCount
	{
		 get { } //Length: 160
	}

	public PropertyInfo Indexer
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public Expression Object
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 100
	}

	internal IndexExpression(Expression instance, PropertyInfo indexer, IReadOnlyList<Expression> arguments) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public int get_ArgumentCount() { }

	public PropertyInfo get_Indexer() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Object() { }

	public sealed override Type get_Type() { }

	public Expression GetArgument(int index) { }

	internal Expression Rewrite(Expression instance, Expression[] arguments) { }

}

