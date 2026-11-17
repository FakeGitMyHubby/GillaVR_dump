namespace UnityEngine.Rendering;

internal struct GPUDrivenLODGroupData
{
	public NativeArray<EntityId> lodGroup; //Field offset: 0x0
	public NativeArray<Vector3> worldSpaceReferencePoint; //Field offset: 0x10
	public NativeArray<float> worldSpaceSize; //Field offset: 0x20
	public NativeArray<InternalLODGroupSettings> groupSettings; //Field offset: 0x30
	public NativeArray<byte> forceLODMask; //Field offset: 0x40
	public NativeArray<EmbeddedLODBuffer> lodBuffer; //Field offset: 0x50
	public NativeArray<EntityId> invalidLODGroup; //Field offset: 0x60
	public bool transformOnly; //Field offset: 0x70

}

