namespace System.Linq.Expressions.Interpreter;

internal static class DelegateHelpers
{
	private sealed class ExpressionQuoter : ExpressionVisitor
	{
		private readonly Dictionary<ParameterExpression, LocalVariable> _variables; //Field offset: 0x10
		private readonly InterpretedFrame _frame; //Field offset: 0x18
		private readonly Stack<HashSet<ParameterExpression>> _shadowedVars; //Field offset: 0x20

		internal ExpressionQuoter(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame) { }

		private IStrongBox GetBox(ParameterExpression variable) { }

		protected internal override Expression VisitBlock(BlockExpression node) { }

		protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

		protected internal override Expression VisitLambda(Expression<T1> node) { }

		protected internal override Expression VisitParameter(ParameterExpression node) { }

	}


	internal static Type MakeDelegate(Type[] types) { }

}

