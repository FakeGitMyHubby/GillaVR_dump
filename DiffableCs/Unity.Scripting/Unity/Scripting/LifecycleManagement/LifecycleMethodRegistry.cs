namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class LifecycleMethodRegistry
{
	private readonly Dictionary<Type, Dictionary<Assembly, List<LifecycleMethodData>>> _lifecycleCallbacks; //Field offset: 0x10
	private readonly Dictionary<Assembly, HashSet<Type>> _assemblyToAttributeTypes; //Field offset: 0x18

	public LifecycleMethodRegistry() { }

	internal void Clear(OrderedAssemblyList assemblies) { }

	internal bool ContainsAttributeType(Type attributeType) { }

	internal List<LifecycleMethodData> Get(Type lifecycleAttributeType, IReadonlyOrderedAssemblyList assemblies) { }

	public void Register(Type lifecycleAttributeType, Assembly assembly, string methodFullName, Action callback) { }

}

