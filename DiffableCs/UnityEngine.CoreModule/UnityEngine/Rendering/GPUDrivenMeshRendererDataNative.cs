namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenMeshRendererDataNative
{
	public EntityId* renderer; //Field offset: 0x0
	public Bounds* localBounds; //Field offset: 0x8
	public Vector4* lightmapScaleOffset; //Field offset: 0x10
	public EntityId* lodGroup; //Field offset: 0x18
	public byte* lodMask; //Field offset: 0x20
	public short* lightmapIndex; //Field offset: 0x28
	public InternalMeshRendererSettings* rendererSettings; //Field offset: 0x30
	public int* rendererPriority; //Field offset: 0x38
	public Matrix4x4* localToWorldMatrix; //Field offset: 0x40
	public Matrix4x4* prevLocalToWorldMatrix; //Field offset: 0x48
	public EntityId* mesh; //Field offset: 0x50
	public InternalMeshLodRendererSettings* meshLodSettings; //Field offset: 0x58
	public ushort* subMeshStartIndex; //Field offset: 0x60
	public RangeInt* subMaterialRange; //Field offset: 0x68
	public uint* rendererUserValues; //Field offset: 0x70
	public ulong* sceneCullingMask; //Field offset: 0x78
	public int rendererCount; //Field offset: 0x80
	public int materialCount; //Field offset: 0x84
	public EntityId* material; //Field offset: 0x88
	public EntityId* invalidRenderer; //Field offset: 0x90
	public int invalidRendererCount; //Field offset: 0x98

}

