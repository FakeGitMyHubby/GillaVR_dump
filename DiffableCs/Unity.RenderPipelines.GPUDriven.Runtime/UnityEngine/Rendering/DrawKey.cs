namespace UnityEngine.Rendering;

internal struct DrawKey : IEnumerable<T>
{
	public EntityId transparentInstanceID; //Field offset: 0x0
	public BatchMeshID meshID; //Field offset: 0x8
	public int submeshIndex; //Field offset: 0xC
	public int activeMeshLod; //Field offset: 0x10
	public BatchMaterialID materialID; //Field offset: 0x14
	public BatchDrawCommandFlags flags; //Field offset: 0x18
	public GPUArchetypeHandle archetype; //Field offset: 0x1C
	public RangeKey range; //Field offset: 0x20
	public int lightmapIndex; //Field offset: 0x3C

	public bool Equals(DrawKey other) { }

	public override int GetHashCode() { }

}

