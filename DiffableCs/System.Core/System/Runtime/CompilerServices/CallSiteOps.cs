namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
[EditorBrowsable(1)]
public static class CallSiteOps
{

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static void AddRule(CallSite<T> site, T rule) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static T Bind(CallSiteBinder binder, CallSite<T> site, object[] args) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static void ClearMatch(CallSite site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static CallSite<T> CreateMatchmaker(CallSite<T> site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static T[] GetCachedRules(RuleCache<T> cache) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static bool GetMatch(CallSite site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static RuleCache<T> GetRuleCache(CallSite<T> site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static T[] GetRules(CallSite<T> site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static void MoveRule(RuleCache<T> cache, T rule, int i) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static bool SetNotMatched(CallSite site) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static void UpdateRules(CallSite<T> this, int matched) { }

}

