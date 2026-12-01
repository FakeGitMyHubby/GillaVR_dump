namespace Unity.Scripting.LifecycleManagement.CodeGen;

public abstract class ClassAutoCleanup
{

	protected ClassAutoCleanup(Type scopeType) { }

	internal ClassAutoCleanup(Type scopeType, ScopeTransitionType cleanOn) { }

	public abstract void Cleanup() { }

}

