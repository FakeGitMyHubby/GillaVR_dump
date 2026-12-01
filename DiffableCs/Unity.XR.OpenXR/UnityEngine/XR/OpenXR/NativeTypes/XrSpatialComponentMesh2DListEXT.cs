namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentMesh2DListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <meshCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialMeshDataEXT* <meshes>k__BackingField; //Field offset: 0x18

	public uint meshCount
	{
		 get { } //Length: 8
	}

	public XrSpatialMeshDataEXT* meshes
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentMesh2DListEXT(void* next, uint meshCount, XrSpatialMeshDataEXT* meshes) { }

	public XrSpatialComponentMesh2DListEXT(uint meshCount, XrSpatialMeshDataEXT* meshes) { }

	public XrSpatialComponentMesh2DListEXT(void* next, NativeArray<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh2DListEXT(NativeArray<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh2DListEXT(void* next, ReadOnly<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh2DListEXT(ReadOnly<XrSpatialMeshDataEXT> meshes) { }

	public uint get_meshCount() { }

	public XrSpatialMeshDataEXT* get_meshes() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

