namespace UnityEngine.Rendering;

internal struct MeshRendererUpdateSection
{
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	public NativeArray<float4x4> localToWorlds; //Field offset: 0x10
	public NativeArray<float4x4> prevLocalToWorlds; //Field offset: 0x20
	public NativeArray<EntityId> meshIDs; //Field offset: 0x30
	public NativeArray<EntityId> materialIDs; //Field offset: 0x40
	public NativeArray<RangeInt> subMaterialRanges; //Field offset: 0x50
	public NativeArray<ushort> subMeshStartIndices; //Field offset: 0x60
	public NativeArray<AABB> localBounds; //Field offset: 0x70
	public NativeArray<InternalMeshRendererSettings> rendererSettings; //Field offset: 0x80
	public NativeArray<EntityId> parentLODGroupIDs; //Field offset: 0x90
	public NativeArray<byte> lodMasks; //Field offset: 0xA0
	public NativeArray<InternalMeshLodRendererSettings> meshLodSettings; //Field offset: 0xB0
	public NativeArray<short> lightmapIndices; //Field offset: 0xC0
	public NativeArray<int> rendererPriorities; //Field offset: 0xD0
	public NativeArray<GPUComponentUpdate> gpuComponentUpdates; //Field offset: 0xE0
	public NativeBitArray renderingEnabled; //Field offset: 0xF0
	public NativeArray<ulong> sceneCullingMasks; //Field offset: 0x100
	public ulong sharedSceneCullingMask; //Field offset: 0x110

}

