namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class IRenderGraphResourcePool
{
	private bool <IntraFrameMemoryAliasing>k__BackingField; //Field offset: 0x10

	public bool IntraFrameMemoryAliasing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected IRenderGraphResourcePool() { }

	public abstract void CheckFrameAllocation(bool onException, int frameIndex) { }

	public abstract void Cleanup() { }

	public bool get_IntraFrameMemoryAliasing() { }

	public abstract void PurgeUnusedResources(int currentFrameIndex) { }

	public void set_IntraFrameMemoryAliasing(bool value) { }

}

