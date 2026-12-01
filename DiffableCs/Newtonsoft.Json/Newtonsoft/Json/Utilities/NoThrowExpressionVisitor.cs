namespace Newtonsoft.Json.Utilities;

internal class NoThrowExpressionVisitor : ExpressionVisitor
{
	internal static readonly object ErrorResult; //Field offset: 0x0

	private static NoThrowExpressionVisitor() { }

	public NoThrowExpressionVisitor() { }

	protected override Expression VisitConditional(ConditionalExpression node) { }

}

