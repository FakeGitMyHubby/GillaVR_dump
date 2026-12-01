namespace Unity.Scripting.LifecycleManagement;

internal struct LifecycleScopeKey : PlayFabRequestEvent<LinkBattleNetAccountRequest>
{
	private readonly Type _scopeType; //Field offset: 0x0
	private readonly object _context; //Field offset: 0x8

	public object Context
	{
		 get { } //Length: 8
	}

	public Type Type
	{
		 get { } //Length: 8
	}

	public LifecycleScopeKey(Type scopeType) { }

	public LifecycleScopeKey(Type scopeType, object context) { }

	public static LifecycleScopeKey CreateFromScope(LifecycleScope scope) { }

	public static LifecycleScopeKey CreateFromScope(LifecycleScopeWithContext<TContext> scope) { }

	public override bool Equals(object obj) { }

	public bool Equals(LifecycleScopeKey other) { }

	public object get_Context() { }

	public Type get_Type() { }

	public override int GetHashCode() { }

}

