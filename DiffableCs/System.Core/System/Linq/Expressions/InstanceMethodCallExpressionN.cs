namespace System.Linq.Expressions;

internal sealed class InstanceMethodCallExpressionN : InstanceMethodCallExpression, List<ProbeVolumePerSceneData>
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x20

	public override int ArgumentCount
	{
		 get { } //Length: 160
	}

	public InstanceMethodCallExpressionN(MethodInfo method, Expression instance, IReadOnlyList<Expression> args) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

