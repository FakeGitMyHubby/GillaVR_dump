namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenFetchMeshesDataNative
{
	public EntityId* meshPtr; //Field offset: 0x0
	public GPUDrivenMeshData* meshDataPtr; //Field offset: 0x8
	public int* subMeshBufferOffsetPtr; //Field offset: 0x10
	public GPUDrivenSubMesh* subMeshDataPtr; //Field offset: 0x18
	public int meshCount; //Field offset: 0x20
	public int subMeshDataCount; //Field offset: 0x24

}

