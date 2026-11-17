namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ParameterExpressionProxy))]
public class ParameterExpression : Expression
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	public bool IsByRef
	{
		 get { } //Length: 12
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 8
	}

	public override Type Type
	{
		 get { } //Length: 48
	}

	internal ParameterExpression(string name) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public bool get_IsByRef() { }

	[CompilerGenerated]
	public string get_Name() { }

	public sealed override ExpressionType get_NodeType() { }

	public override Type get_Type() { }

	internal virtual bool GetIsByRef() { }

	internal static ParameterExpression Make(Type type, string name, bool isByRef) { }

}

