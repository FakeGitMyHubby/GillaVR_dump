namespace Unity.Scripting.LifecycleManagement;

internal abstract class ImplicitLifecycleScope : LifecycleScope
{

	[NullableContext(1)]
	protected ImplicitLifecycleScope(string name) { }

}

