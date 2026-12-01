namespace UnityEngine.Rendering;

internal class DebugRendererBatcherStats : List<AssetEntry>
{
	public NativeList<InstanceCullerViewStats> instanceCullerStats; //Field offset: 0x10
	public NativeList<InstanceOcclusionEventStats> instanceOcclusionEventStats; //Field offset: 0x18
	public NativeList<DebugOccluderStats> occluderStats; //Field offset: 0x20

	public DebugRendererBatcherStats() { }

	public void Dispose() { }

	public void FinalizeInstanceCullerViewStats() { }

	private InstanceOcclusionEventStats GetLastInstanceOcclusionEventStatsForView(int viewIndex) { }

}

