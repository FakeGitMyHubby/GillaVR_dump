namespace UnityEngine.Rendering;

internal struct LODGroupUpdateSection
{
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	public NativeArray<float3> worldSpaceReferencePoints; //Field offset: 0x10
	public NativeArray<float> worldSpaceSizes; //Field offset: 0x20
	public NativeArray<InternalLODGroupSettings> lodGroupSettings; //Field offset: 0x30
	public NativeArray<byte> forceLODMask; //Field offset: 0x40
	public NativeArray<EmbeddedLODBuffer> lodBuffers; //Field offset: 0x50

	public LODGroupComponentMask BuildComponentMask() { }

}

