namespace System.Linq.Expressions;

internal sealed class ExpressionStringBuilder : ExpressionVisitor
{
	private readonly StringBuilder _out; //Field offset: 0x10
	private Dictionary<object, int> _ids; //Field offset: 0x18

	private ExpressionStringBuilder() { }

	internal static string CatchBlockToString(CatchBlock node) { }

	private void DumpLabel(LabelTarget target) { }

	internal static string ExpressionToString(Expression node) { }

	private int GetId(object o) { }

	private int GetLabelId(LabelTarget label) { }

	private int GetParamId(ParameterExpression p) { }

	private static bool IsBool(Expression node) { }

	private void Out(string s) { }

	private void Out(char c) { }

	private void OutMember(Expression instance, MemberInfo member) { }

	public override string ToString() { }

	protected internal override Expression VisitBinary(BinaryExpression node) { }

	protected internal override Expression VisitBlock(BlockExpression node) { }

	protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

	protected internal override Expression VisitConditional(ConditionalExpression node) { }

	protected internal override Expression VisitConstant(ConstantExpression node) { }

	protected internal override Expression VisitDefault(DefaultExpression node) { }

	private void VisitExpressions(char open, ReadOnlyCollection<TDelegate> expressions, char close) { }

	private void VisitExpressions(char open, ReadOnlyCollection<T> expressions, char close, string seperator) { }

	protected internal override Expression VisitExtension(Expression node) { }

	protected internal override Expression VisitGoto(GotoExpression node) { }

	protected internal override Expression VisitIndex(IndexExpression node) { }

	protected internal override Expression VisitInvocation(InvocationExpression node) { }

	protected internal override Expression VisitLabel(LabelExpression node) { }

	protected internal override Expression VisitLambda(Expression<T> node) { }

	protected internal override Expression VisitLoop(LoopExpression node) { }

	protected internal override Expression VisitMember(MemberExpression node) { }

	protected internal override Expression VisitMethodCall(MethodCallExpression node) { }

	protected internal override Expression VisitNewArray(NewArrayExpression node) { }

	protected internal override Expression VisitParameter(ParameterExpression node) { }

	protected internal override Expression VisitTry(TryExpression node) { }

	protected internal override Expression VisitTypeBinary(TypeBinaryExpression node) { }

	protected internal override Expression VisitUnary(UnaryExpression node) { }

}

