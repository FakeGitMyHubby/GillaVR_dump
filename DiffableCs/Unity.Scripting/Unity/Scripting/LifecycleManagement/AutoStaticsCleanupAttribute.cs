namespace Unity.Scripting.LifecycleManagement;

[AttributeUsage(908, AllowMultiple = True)]
[Nullable(0)]
[NullableContext(2)]
public sealed class AutoStaticsCleanupAttribute : Attribute
{
	[CompilerGenerated]
	private Type <ScopeType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ScopeTransitionType <TransitionType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CleanupStrategy <CleanupStrategy>k__BackingField; //Field offset: 0x1C

	internal CleanupStrategy CleanupStrategy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal Type ScopeType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal ScopeTransitionType TransitionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AutoStaticsCleanupAttribute() { }

	internal AutoStaticsCleanupAttribute(Type scopeType = null, ScopeTransitionType transitionType = null, CleanupStrategy cleanupStrategy = null) { }

	[CompilerGenerated]
	internal CleanupStrategy get_CleanupStrategy() { }

	[CompilerGenerated]
	internal Type get_ScopeType() { }

	[CompilerGenerated]
	internal ScopeTransitionType get_TransitionType() { }

	[CompilerGenerated]
	internal void set_CleanupStrategy(CleanupStrategy value) { }

	[CompilerGenerated]
	internal void set_ScopeType(Type value) { }

	[CompilerGenerated]
	internal void set_TransitionType(ScopeTransitionType value) { }

}

