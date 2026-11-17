namespace System.Runtime.CompilerServices;

public abstract class CallSiteBinder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Converter<ParameterInfo, ParameterExpression> <>9__20_0; //Field offset: 0x0
		public static Converter<ParameterExpression, Expression> <>9__20_1; //Field offset: 0x0
		public static Converter<ParameterInfo, ParameterExpression> <>9__21_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ParameterExpression <CreateCustomNoMatchDelegate>b__21_0(ParameterInfo p) { }

		internal ParameterExpression <CreateCustomUpdateDelegate>b__20_0(ParameterInfo p) { }

		internal Expression <CreateCustomUpdateDelegate>b__20_1(ParameterExpression p) { }

	}

	[CompilerGenerated]
	private static readonly LabelTarget <UpdateLabel>k__BackingField; //Field offset: 0x0
	internal Dictionary<Type, object> Cache; //Field offset: 0x10

	public static LabelTarget UpdateLabel
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static CallSiteBinder() { }

	protected CallSiteBinder() { }

	public abstract Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel) { }

	internal T BindCore(CallSite<T> site, object[] args) { }

	public virtual T BindDelegate(CallSite<T> site, object[] args) { }

	protected void CacheTarget(T target) { }

	[CompilerGenerated]
	public static LabelTarget get_UpdateLabel() { }

	internal RuleCache<T> GetRuleCache() { }

	private static Expression<T> Stitch(Expression binding, LambdaSignature<T> signature) { }

}

