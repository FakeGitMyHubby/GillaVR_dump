namespace UnityEngine.Rendering;

internal struct InstanceCullerViewStats
{
	public BatchCullingViewType viewType; //Field offset: 0x0
	public EntityId viewID; //Field offset: 0x8
	public int splitIndex; //Field offset: 0x10
	public int visibleInstancesOnCPU; //Field offset: 0x14
	public int visibleInstancesOnGPU; //Field offset: 0x18
	public int visiblePrimitivesOnCPU; //Field offset: 0x1C
	public int visiblePrimitivesOnGPU; //Field offset: 0x20
	public int drawCommands; //Field offset: 0x24

}

