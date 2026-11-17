namespace Unity.Scripting.LifecycleManagement;

internal abstract class LifecycleScope : LifecycleScopeBase
{

	[NullableContext(1)]
	protected LifecycleScope(string name) { }

}

