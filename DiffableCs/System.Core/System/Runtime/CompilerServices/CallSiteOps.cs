namespace System.Runtime.CompilerServices;

public static class CallSiteOps
{

	public static void AddRule(CallSite<T> site, T rule) { }

	public static T Bind(CallSiteBinder binder, CallSite<T> site, object[] args) { }

	public static void ClearMatch(CallSite site) { }

	public static CallSite<T> CreateMatchmaker(CallSite<T> site) { }

	public static T[] GetCachedRules(RuleCache<T> cache) { }

	public static bool GetMatch(CallSite site) { }

	public static RuleCache<T> GetRuleCache(CallSite<T> site) { }

	public static T[] GetRules(CallSite<T> site) { }

	public static void MoveRule(RuleCache<T> cache, T rule, int i) { }

	public static bool SetNotMatched(CallSite site) { }

	public static void UpdateRules(CallSite<T> this, int matched) { }

}

