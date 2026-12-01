namespace Unity.Scripting.LifecycleManagement;

public sealed class AutoStaticsCleanupAttribute : Attribute
{
	private Type <ScopeType>k__BackingField; //Field offset: 0x10
	private ScopeTransitionType <TransitionType>k__BackingField; //Field offset: 0x18
	private CleanupStrategy <CleanupStrategy>k__BackingField; //Field offset: 0x1C

	internal CleanupStrategy CleanupStrategy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Type ScopeType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ScopeTransitionType TransitionType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AutoStaticsCleanupAttribute() { }

	internal AutoStaticsCleanupAttribute(Type scopeType = null, ScopeTransitionType transitionType = null, CleanupStrategy cleanupStrategy = null) { }

	internal CleanupStrategy get_CleanupStrategy() { }

	internal Type get_ScopeType() { }

	internal ScopeTransitionType get_TransitionType() { }

	internal void set_CleanupStrategy(CleanupStrategy value) { }

	internal void set_ScopeType(Type value) { }

	internal void set_TransitionType(ScopeTransitionType value) { }

}

