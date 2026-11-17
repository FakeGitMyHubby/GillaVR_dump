namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenLODGroupDataNative
{
	public EntityId* lodGroup; //Field offset: 0x0
	public Vector3* worldSpaceReferencePoint; //Field offset: 0x8
	public float* worldSpaceSize; //Field offset: 0x10
	public InternalLODGroupSettings* groupSettings; //Field offset: 0x18
	public byte* forceLODMask; //Field offset: 0x20
	public EmbeddedLODBuffer* lodBuffer; //Field offset: 0x28
	public int lodGroupCount; //Field offset: 0x30
	public EntityId* invalidLODGroups; //Field offset: 0x38
	public int invalidLODGroupCount; //Field offset: 0x40
	public bool transformOnly; //Field offset: 0x44

}

