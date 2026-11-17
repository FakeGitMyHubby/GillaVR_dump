namespace UnityEngine.Rendering;

internal struct InstanceOcclusionEventStats
{
	public EntityId viewID; //Field offset: 0x0
	public InstanceOcclusionEventType eventType; //Field offset: 0x8
	public int occluderVersion; //Field offset: 0xC
	public int subviewMask; //Field offset: 0x10
	public OcclusionTest occlusionTest; //Field offset: 0x14
	public int visibleInstances; //Field offset: 0x18
	public int culledInstances; //Field offset: 0x1C
	public int visiblePrimitives; //Field offset: 0x20
	public int culledPrimitives; //Field offset: 0x24

}

