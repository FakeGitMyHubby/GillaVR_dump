namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(NewArrayExpressionProxy))]
public class NewArrayExpression : Expression
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ReadOnlyCollection<Expression> <Expressions>k__BackingField; //Field offset: 0x18

	public ReadOnlyCollection<Expression> Expressions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal NewArrayExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[CompilerGenerated]
	public ReadOnlyCollection<Expression> get_Expressions() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	internal static NewArrayExpression Make(ExpressionType nodeType, Type type, ReadOnlyCollection<Expression> expressions) { }

	public NewArrayExpression Update(IEnumerable<Expression> expressions) { }

}

