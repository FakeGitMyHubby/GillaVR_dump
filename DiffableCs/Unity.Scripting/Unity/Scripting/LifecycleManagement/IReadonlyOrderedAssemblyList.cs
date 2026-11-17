namespace Unity.Scripting.LifecycleManagement;

[NullableContext(1)]
internal interface IReadonlyOrderedAssemblyList : IEquatable<T>, T, IEquatable<T>, T
{

	public bool Contains(string assemblyName) { }

	public bool Contains(AssemblyName assemblyName) { }

}

