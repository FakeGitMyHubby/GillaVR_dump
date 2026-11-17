namespace UnityEngine.Rendering;

public struct OccluderParameters
{
	public EntityId viewInstanceID; //Field offset: 0x0
	public int subviewCount; //Field offset: 0x8
	public TextureHandle depthTexture; //Field offset: 0xC
	public Vector2Int depthSize; //Field offset: 0x1C
	public bool depthIsArray; //Field offset: 0x24

	public OccluderParameters(EntityId viewInstanceID) { }

}

