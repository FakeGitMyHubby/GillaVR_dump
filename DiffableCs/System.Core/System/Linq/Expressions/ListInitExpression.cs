namespace System.Linq.Expressions;

public sealed class ListInitExpression : Expression
{
	private readonly NewExpression <NewExpression>k__BackingField; //Field offset: 0x10
	private readonly ReadOnlyCollection<ElementInit> <Initializers>k__BackingField; //Field offset: 0x18

	public ReadOnlyCollection<ElementInit> Initializers
	{
		 get { } //Length: 8
	}

	public NewExpression NewExpression
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<ElementInit> get_Initializers() { }

	public NewExpression get_NewExpression() { }

}

