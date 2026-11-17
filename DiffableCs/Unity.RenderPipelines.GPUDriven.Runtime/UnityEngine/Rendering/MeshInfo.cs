namespace UnityEngine.Rendering;

internal struct MeshInfo
{
	public BatchMeshID meshID; //Field offset: 0x0
	public int meshLodCount; //Field offset: 0x4
	public LodSelectionCurve meshLodSelectionCurve; //Field offset: 0x8
	public EmbeddedArray64<GPUDrivenSubMesh> subMeshes; //Field offset: 0x10

	public bool isLodSelectionActive
	{
		 get { } //Length: 16
	}

	public bool EqualsSourceData(in GPUDrivenMeshData otherData, NativeArray<GPUDrivenSubMesh> otherSubMeshes) { }

	public bool get_isLodSelectionActive() { }

}

