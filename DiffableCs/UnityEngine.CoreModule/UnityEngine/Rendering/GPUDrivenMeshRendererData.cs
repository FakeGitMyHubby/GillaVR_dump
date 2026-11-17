namespace UnityEngine.Rendering;

internal struct GPUDrivenMeshRendererData
{
	public NativeArray<EntityId> renderer; //Field offset: 0x0
	public NativeArray<Bounds> localBounds; //Field offset: 0x10
	public NativeArray<Vector4> lightmapScaleOffset; //Field offset: 0x20
	public NativeArray<EntityId> lodGroup; //Field offset: 0x30
	public NativeArray<byte> lodMask; //Field offset: 0x40
	public NativeArray<short> lightmapIndex; //Field offset: 0x50
	public NativeArray<InternalMeshRendererSettings> rendererSettings; //Field offset: 0x60
	public NativeArray<int> rendererPriority; //Field offset: 0x70
	public NativeArray<Matrix4x4> localToWorldMatrix; //Field offset: 0x80
	public NativeArray<Matrix4x4> prevLocalToWorldMatrix; //Field offset: 0x90
	public NativeArray<EntityId> mesh; //Field offset: 0xA0
	public NativeArray<InternalMeshLodRendererSettings> meshLodSettings; //Field offset: 0xB0
	public NativeArray<ushort> subMeshStartIndex; //Field offset: 0xC0
	public NativeArray<RangeInt> subMaterialRange; //Field offset: 0xD0
	public NativeArray<uint> rendererUserValues; //Field offset: 0xE0
	public NativeArray<ulong> sceneCullingMask; //Field offset: 0xF0
	public NativeArray<EntityId> material; //Field offset: 0x100
	public NativeArray<EntityId> invalidRenderer; //Field offset: 0x110

}

