namespace UnityEngine.UIElements.UIR;

internal struct DepthOrderedDirtyTracking
{
	public RenderTree owner; //Field offset: 0x0
	public List<RenderData> heads; //Field offset: 0x8
	public List<RenderData> tails; //Field offset: 0x10
	public int[] minDepths; //Field offset: 0x18
	public int[] maxDepths; //Field offset: 0x20
	public uint dirtyID; //Field offset: 0x28

	public void ClearDirty(RenderData renderData, RenderDataDirtyTypes dirtyTypesInverse) { }

	public void EnsureFits(int maxDepth) { }

	public void RegisterDirty(RenderData renderData, RenderDataDirtyTypes dirtyTypes, RenderDataDirtyTypeClasses dirtyTypeClass) { }

	public void Reset() { }

}

