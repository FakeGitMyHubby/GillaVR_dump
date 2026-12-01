namespace System.Linq.Expressions;

public class MethodCallExpression : Expression, T
{
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

	public virtual int ArgumentCount
	{
		 get { } //Length: 40
	}

	public MethodInfo Method
	{
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public Expression Object
	{
		 get { } //Length: 12
	}

	public sealed override Type Type
	{
		 get { } //Length: 32
	}

	internal MethodCallExpression(MethodInfo method) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public virtual int get_ArgumentCount() { }

	public MethodInfo get_Method() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Object() { }

	public sealed override Type get_Type() { }

	public virtual Expression GetArgument(int index) { }

	internal virtual Expression GetInstance() { }

	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

