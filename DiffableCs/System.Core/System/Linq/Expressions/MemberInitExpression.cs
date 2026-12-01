namespace System.Linq.Expressions;

public sealed class MemberInitExpression : Expression
{
	private readonly NewExpression <NewExpression>k__BackingField; //Field offset: 0x10
	private readonly ReadOnlyCollection<MemberBinding> <Bindings>k__BackingField; //Field offset: 0x18

	public ReadOnlyCollection<MemberBinding> Bindings
	{
		 get { } //Length: 8
	}

	public NewExpression NewExpression
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<MemberBinding> get_Bindings() { }

	public NewExpression get_NewExpression() { }

}

