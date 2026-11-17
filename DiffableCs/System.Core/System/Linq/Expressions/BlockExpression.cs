namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(BlockExpressionProxy))]
public class BlockExpression : Expression
{

	[ExcludeFromCodeCoverage]
	internal virtual int ExpressionCount
	{
		 get { } //Length: 40
	}

	public ReadOnlyCollection<Expression> Expressions
	{
		 get { } //Length: 12
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public override Type Type
	{
		 get { } //Length: 64
	}

	public ReadOnlyCollection<ParameterExpression> Variables
	{
		 get { } //Length: 16
	}

	internal BlockExpression() { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	internal virtual int get_ExpressionCount() { }

	public ReadOnlyCollection<Expression> get_Expressions() { }

	public sealed override ExpressionType get_NodeType() { }

	public override Type get_Type() { }

	public ReadOnlyCollection<ParameterExpression> get_Variables() { }

	[ExcludeFromCodeCoverage]
	internal virtual Expression GetExpression(int index) { }

	[ExcludeFromCodeCoverage]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	internal virtual ReadOnlyCollection<ParameterExpression> GetOrMakeVariables() { }

	internal static ReadOnlyCollection<Expression> ReturnReadOnlyExpressions(BlockExpression provider, ref object collection) { }

	[ExcludeFromCodeCoverage]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

