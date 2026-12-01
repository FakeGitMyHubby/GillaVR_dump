namespace System.Linq.Expressions;

public sealed class SwitchExpression : Expression
{
	private readonly Expression <SwitchValue>k__BackingField; //Field offset: 0x10
	private readonly ReadOnlyCollection<SwitchCase> <Cases>k__BackingField; //Field offset: 0x18
	private readonly Expression <DefaultBody>k__BackingField; //Field offset: 0x20
	private readonly MethodInfo <Comparison>k__BackingField; //Field offset: 0x28

	public ReadOnlyCollection<SwitchCase> Cases
	{
		 get { } //Length: 8
	}

	public MethodInfo Comparison
	{
		 get { } //Length: 8
	}

	public Expression DefaultBody
	{
		 get { } //Length: 8
	}

	public Expression SwitchValue
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<SwitchCase> get_Cases() { }

	public MethodInfo get_Comparison() { }

	public Expression get_DefaultBody() { }

	public Expression get_SwitchValue() { }

}

