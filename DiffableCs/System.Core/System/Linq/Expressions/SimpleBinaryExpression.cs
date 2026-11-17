namespace System.Linq.Expressions;

internal class SimpleBinaryExpression : BinaryExpression
{
	[CompilerGenerated]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x28

	public sealed override ExpressionType NodeType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal SimpleBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type) { }

	[CompilerGenerated]
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

}

