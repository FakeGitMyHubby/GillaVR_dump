namespace System.Linq.Expressions;

public class BinaryExpression : Expression
{
	private readonly Expression <Right>k__BackingField; //Field offset: 0x10
	private readonly Expression <Left>k__BackingField; //Field offset: 0x18

	public override bool CanReduce
	{
		 get { } //Length: 36
	}

	public LambdaExpression Conversion
	{
		 get { } //Length: 12
	}

	public bool IsLifted
	{
		 get { } //Length: 400
	}

	internal bool IsLiftedLogical
	{
		 get { } //Length: 360
	}

	public bool IsLiftedToNull
	{
		 get { } //Length: 140
	}

	internal bool IsReferenceComparison
	{
		 get { } //Length: 212
	}

	public Expression Left
	{
		 get { } //Length: 8
	}

	public MethodInfo Method
	{
		 get { } //Length: 12
	}

	public Expression Right
	{
		 get { } //Length: 8
	}

	internal BinaryExpression(Expression left, Expression right) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public override bool get_CanReduce() { }

	public LambdaExpression get_Conversion() { }

	public bool get_IsLifted() { }

	internal bool get_IsLiftedLogical() { }

	public bool get_IsLiftedToNull() { }

	internal bool get_IsReferenceComparison() { }

	public Expression get_Left() { }

	public MethodInfo get_Method() { }

	public Expression get_Right() { }

	private static ExpressionType GetBinaryOpFromAssignmentOp(ExpressionType op) { }

	internal virtual LambdaExpression GetConversion() { }

	internal virtual MethodInfo GetMethod() { }

	private static bool IsOpAssignment(ExpressionType op) { }

	public override Expression Reduce() { }

	private Expression ReduceIndex() { }

	private Expression ReduceMember() { }

	internal Expression ReduceUserdefinedLifted() { }

	private Expression ReduceVariable() { }

	public BinaryExpression Update(Expression left, LambdaExpression conversion, Expression right) { }

}

