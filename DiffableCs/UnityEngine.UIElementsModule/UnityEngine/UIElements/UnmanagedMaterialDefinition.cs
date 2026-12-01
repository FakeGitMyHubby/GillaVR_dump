namespace UnityEngine.UIElements;

internal struct UnmanagedMaterialDefinition : IEnumerator<T>
{
	public static readonly UnmanagedMaterialDefinition Empty; //Field offset: 0x0
	public UnmanagedRefCountedList<UnmanagedMaterialPropertyValue> propertyValues; //Field offset: 0x0
	public EntityId material; //Field offset: 0x8

	internal MaterialPropertyBlock BuildPropertyBlock() { }

	public void CopyFrom(UnmanagedMaterialDefinition other) { }

	public void CopyFrom(MaterialDefinition other) { }

	public void Dispose() { }

	public bool Equals(UnmanagedMaterialDefinition other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(UnmanagedMaterialDefinition left, UnmanagedMaterialDefinition right) { }

	public static bool op_Inequality(UnmanagedMaterialDefinition left, UnmanagedMaterialDefinition right) { }

}

