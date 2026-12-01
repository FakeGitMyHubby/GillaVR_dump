namespace System.Linq.Expressions;

public sealed class TryExpression : Expression
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	private readonly Expression <Body>k__BackingField; //Field offset: 0x18
	private readonly ReadOnlyCollection<CatchBlock> <Handlers>k__BackingField; //Field offset: 0x20
	private readonly Expression <Finally>k__BackingField; //Field offset: 0x28
	private readonly Expression <Fault>k__BackingField; //Field offset: 0x30

	public Expression Body
	{
		 get { } //Length: 8
	}

	public Expression Fault
	{
		 get { } //Length: 8
	}

	public Expression Finally
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<CatchBlock> Handlers
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	internal TryExpression(Type type, Expression body, Expression finally, Expression fault, ReadOnlyCollection<CatchBlock> handlers) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public Expression get_Body() { }

	public Expression get_Fault() { }

	public Expression get_Finally() { }

	public ReadOnlyCollection<CatchBlock> get_Handlers() { }

	public sealed override ExpressionType get_NodeType() { }

	public sealed override Type get_Type() { }

	public TryExpression Update(Expression body, IEnumerable<CatchBlock> handlers, Expression finally, Expression fault) { }

}

