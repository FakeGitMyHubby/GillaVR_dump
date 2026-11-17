namespace Unity.Scripting.LifecycleManagement.CodeGen;

[Nullable(0)]
[NullableContext(1)]
public abstract class ClassAutoCleanup
{

	protected ClassAutoCleanup(Type scopeType) { }

	internal ClassAutoCleanup(Type scopeType, ScopeTransitionType cleanOn) { }

	public abstract void Cleanup() { }

}

