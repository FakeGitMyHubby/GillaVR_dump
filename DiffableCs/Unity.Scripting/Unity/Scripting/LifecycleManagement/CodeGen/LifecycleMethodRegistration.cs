namespace Unity.Scripting.LifecycleManagement.CodeGen;

[EditorBrowsable(1)]
public static class LifecycleMethodRegistration
{

	[NullableContext(1)]
	public static void Register(Type lifecycleAttributeType, Assembly assembly, string methodFullName, Action callback) { }

}

