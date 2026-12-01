namespace System.Linq.Expressions;

public class NewArrayExpression : Expression
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	private readonly ReadOnlyCollection<Expression> <Expressions>k__BackingField; //Field offset: 0x18

	public ReadOnlyCollection<Expression> Expressions
	{
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		 get { } //Length: 8
	}

	internal NewArrayExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public ReadOnlyCollection<Expression> get_Expressions() { }

	public sealed override Type get_Type() { }

	internal static NewArrayExpression Make(ExpressionType nodeType, Type type, ReadOnlyCollection<Expression> expressions) { }

	public NewArrayExpression Update(IEnumerable<Expression> expressions) { }

}

