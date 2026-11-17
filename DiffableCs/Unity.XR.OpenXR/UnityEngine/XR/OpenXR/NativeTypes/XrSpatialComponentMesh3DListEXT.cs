namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentMesh3DListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <meshCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialMeshDataEXT* <meshes>k__BackingField; //Field offset: 0x18

	public uint meshCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialMeshDataEXT* meshes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentMesh3DListEXT(void* next, uint meshCount, XrSpatialMeshDataEXT* meshes) { }

	public XrSpatialComponentMesh3DListEXT(uint meshCount, XrSpatialMeshDataEXT* meshes) { }

	public XrSpatialComponentMesh3DListEXT(void* next, NativeArray<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh3DListEXT(NativeArray<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh3DListEXT(void* next, ReadOnly<XrSpatialMeshDataEXT> meshes) { }

	public XrSpatialComponentMesh3DListEXT(ReadOnly<XrSpatialMeshDataEXT> meshes) { }

	[CompilerGenerated]
	public uint get_meshCount() { }

	[CompilerGenerated]
	public XrSpatialMeshDataEXT* get_meshes() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

