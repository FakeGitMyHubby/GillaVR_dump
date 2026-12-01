namespace Unity.Scripting.LifecycleManagement;

internal abstract class LifecycleScopeWithContext`1 : LifecycleScopeBase
{
	private readonly TContext <Context>k__BackingField; //Field offset: 0x0

	internal TContext Context
	{
		 get { } //Length: 8
	}

	protected LifecycleScopeWithContext`1(string name, TContext context) { }

	internal TContext get_Context() { }

}

