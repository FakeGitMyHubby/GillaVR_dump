namespace System.Linq.Expressions;

internal sealed class FieldExpression : MemberExpression
{
	private readonly FieldInfo _field; //Field offset: 0x18

	public sealed override Type Type
	{
		 get { } //Length: 32
	}

	public FieldExpression(Expression expression, FieldInfo member) { }

	public sealed override Type get_Type() { }

	internal override MemberInfo GetMember() { }

}

