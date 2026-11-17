namespace System.Dynamic;

public abstract class DynamicMetaObjectBinder : CallSiteBinder
{

	internal virtual bool IsStandardBinder
	{
		 get { } //Length: 8
	}

	public virtual Type ReturnType
	{
		 get { } //Length: 48
	}

	protected DynamicMetaObjectBinder() { }

	public sealed override Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel) { }

	public abstract DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	private static DynamicMetaObject[] CreateArgumentMetaObjects(object[] args, ReadOnlyCollection<ParameterExpression> parameters) { }

	internal virtual bool get_IsStandardBinder() { }

	public virtual Type get_ReturnType() { }

	public Expression GetUpdateExpression(Type type) { }

}

