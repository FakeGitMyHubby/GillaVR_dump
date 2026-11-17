namespace Unity.Scripting.LifecycleManagement;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct LifecycleScopeKey : T
{
	private readonly Type _scopeType; //Field offset: 0x0
	[Nullable(2)]
	private readonly object _context; //Field offset: 0x8

	[Nullable(2)]
	public object Context
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public Type Type
	{
		 get { } //Length: 8
	}

	public LifecycleScopeKey(Type scopeType) { }

	public LifecycleScopeKey(Type scopeType, object context) { }

	public static LifecycleScopeKey CreateFromScope(LifecycleScope scope) { }

	public static LifecycleScopeKey CreateFromScope(LifecycleScopeWithContext<T> scope) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(LifecycleScopeKey other) { }

	[NullableContext(2)]
	public object get_Context() { }

	public Type get_Type() { }

	public override int GetHashCode() { }

}

