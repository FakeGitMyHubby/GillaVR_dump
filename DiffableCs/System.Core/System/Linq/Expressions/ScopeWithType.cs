namespace System.Linq.Expressions;

internal sealed class ScopeWithType : ScopeN
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x20

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ScopeWithType(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> expressions, Type type) { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

