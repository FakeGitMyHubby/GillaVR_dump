namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(MethodCallExpressionProxy))]
public class MethodCallExpression : Expression, ICollection<TValue>
{
	[CompilerGenerated]
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

	[ExcludeFromCodeCoverage]
	public virtual int ArgumentCount
	{
		 get { } //Length: 40
	}

	public MethodInfo Method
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
		 get { } //Length: 12
	}

	public sealed override Type Type
	{
		 get { } //Length: 32
	}

	internal MethodCallExpression(MethodInfo method) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public virtual int get_ArgumentCount() { }

	[CompilerGenerated]
	public MethodInfo get_Method() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Object() { }

	public sealed override Type get_Type() { }

	[ExcludeFromCodeCoverage]
	public virtual Expression GetArgument(int index) { }

	internal virtual Expression GetInstance() { }

	[ExcludeFromCodeCoverage]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

