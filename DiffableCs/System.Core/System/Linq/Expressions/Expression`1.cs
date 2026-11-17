namespace System.Linq.Expressions;

public class Expression`1 : LambdaExpression
{

	internal override Type PublicType
	{
		 get { } //Length: 56
	}

	internal sealed override Type TypeCore
	{
		 get { } //Length: 56
	}

	internal Expression`1(Expression body) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public TDelegate Compile() { }

	public TDelegate Compile(bool preferInterpretation) { }

	internal override Type get_PublicType() { }

	internal sealed override Type get_TypeCore() { }

	[ExcludeFromCodeCoverage]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

