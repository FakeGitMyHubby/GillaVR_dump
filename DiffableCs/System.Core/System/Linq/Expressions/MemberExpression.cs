namespace System.Linq.Expressions;

public class MemberExpression : Expression
{
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x10

	public Expression Expression
	{
		 get { } //Length: 8
	}

	public MemberInfo Member
	{
		 get { } //Length: 12
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	internal MemberExpression(Expression expression) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public Expression get_Expression() { }

	public MemberInfo get_Member() { }

	public sealed override ExpressionType get_NodeType() { }

	internal virtual MemberInfo GetMember() { }

	internal static PropertyExpression Make(Expression expression, PropertyInfo property) { }

	internal static FieldExpression Make(Expression expression, FieldInfo field) { }

	public MemberExpression Update(Expression expression) { }

}

