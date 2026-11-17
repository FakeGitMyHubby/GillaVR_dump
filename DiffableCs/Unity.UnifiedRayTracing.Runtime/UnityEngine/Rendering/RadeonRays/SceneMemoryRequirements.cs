namespace UnityEngine.Rendering.RadeonRays;

internal class SceneMemoryRequirements
{
	public ulong buildScratchSizeInDwords; //Field offset: 0x10
	public ulong[] bottomLevelBvhSizeInNodes; //Field offset: 0x18
	public uint[] bottomLevelBvhOffsetInNodes; //Field offset: 0x20
	public ulong[] bottomLevelBvhLeavesSizeInNodes; //Field offset: 0x28
	public uint[] bottomLevelBvhLeavesOffsetInNodes; //Field offset: 0x30
	public ulong totalBottomLevelBvhSizeInNodes; //Field offset: 0x38
	public ulong totalBottomLevelBvhLeavesSizeInNodes; //Field offset: 0x40

	public SceneMemoryRequirements() { }

}

