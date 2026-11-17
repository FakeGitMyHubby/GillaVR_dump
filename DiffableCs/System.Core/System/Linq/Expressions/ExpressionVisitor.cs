namespace System.Linq.Expressions;

public abstract class ExpressionVisitor
{

	protected ExpressionVisitor() { }

	private static BinaryExpression ValidateBinary(BinaryExpression before, BinaryExpression after) { }

	private static void ValidateChildType(Type before, Type after, string methodName) { }

	private static UnaryExpression ValidateUnary(UnaryExpression before, UnaryExpression after) { }

	public static ReadOnlyCollection<T> Visit(ReadOnlyCollection<T> nodes, Func<T, T> elementVisitor) { }

	public virtual Expression Visit(Expression node) { }

	public ReadOnlyCollection<Expression> Visit(ReadOnlyCollection<Expression> nodes) { }

	public T VisitAndConvert(T node, string callerName) { }

	public ReadOnlyCollection<T> VisitAndConvert(ReadOnlyCollection<T> nodes, string callerName) { }

	private Expression[] VisitArguments(IArgumentProvider nodes) { }

	protected internal virtual Expression VisitBinary(BinaryExpression node) { }

	protected internal virtual Expression VisitBlock(BlockExpression node) { }

	protected virtual CatchBlock VisitCatchBlock(CatchBlock node) { }

	protected internal virtual Expression VisitConditional(ConditionalExpression node) { }

	protected internal virtual Expression VisitConstant(ConstantExpression node) { }

	protected internal virtual Expression VisitDefault(DefaultExpression node) { }

	protected internal virtual Expression VisitExtension(Expression node) { }

	protected internal virtual Expression VisitGoto(GotoExpression node) { }

	protected internal virtual Expression VisitIndex(IndexExpression node) { }

	protected internal virtual Expression VisitInvocation(InvocationExpression node) { }

	protected internal virtual Expression VisitLabel(LabelExpression node) { }

	protected virtual LabelTarget VisitLabelTarget(LabelTarget node) { }

	protected internal virtual Expression VisitLambda(Expression<T> node) { }

	protected internal virtual Expression VisitLoop(LoopExpression node) { }

	protected internal virtual Expression VisitMember(MemberExpression node) { }

	protected internal virtual Expression VisitMethodCall(MethodCallExpression node) { }

	protected internal virtual Expression VisitNewArray(NewArrayExpression node) { }

	protected internal virtual Expression VisitParameter(ParameterExpression node) { }

	private ParameterExpression[] VisitParameters(IParameterProvider nodes, string callerName) { }

	protected internal virtual Expression VisitTry(TryExpression node) { }

	protected internal virtual Expression VisitTypeBinary(TypeBinaryExpression node) { }

	protected internal virtual Expression VisitUnary(UnaryExpression node) { }

}

