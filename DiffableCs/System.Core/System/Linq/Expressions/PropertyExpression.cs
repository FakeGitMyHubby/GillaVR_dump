namespace System.Linq.Expressions;

internal sealed class PropertyExpression : MemberExpression
{
	private readonly PropertyInfo _property; //Field offset: 0x18

	public sealed override Type Type
	{
		 get { } //Length: 32
	}

	public PropertyExpression(Expression expression, PropertyInfo member) { }

	public sealed override Type get_Type() { }

	internal override MemberInfo GetMember() { }

}

