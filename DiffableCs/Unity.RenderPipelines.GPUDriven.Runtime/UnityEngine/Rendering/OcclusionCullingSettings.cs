namespace UnityEngine.Rendering;

public struct OcclusionCullingSettings
{
	public EntityId viewInstanceID; //Field offset: 0x0
	public OcclusionTest occlusionTest; //Field offset: 0x8
	public int instanceMultiplier; //Field offset: 0xC

	public OcclusionCullingSettings(EntityId viewInstanceID, OcclusionTest occlusionTest) { }

}

