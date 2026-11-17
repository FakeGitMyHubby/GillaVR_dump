namespace UnityEngine.Rendering.Universal;

internal class DecalCreateDrawCallSystem
{
	private enum Version : int
	{
		Initial = null,
		RenderingLayerMask = null,
		Count = null,
	}

	private DecalEntityManager m_EntityManager; //Field offset: 0x10
	private ProfilingSampler m_Sampler; //Field offset: 0x18
	private float m_MaxDrawDistance; //Field offset: 0x20

	public float maxDrawDistance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DecalCreateDrawCallSystem(DecalEntityManager entityManager, float maxDrawDistance) { }

	public void Execute() { }

	private void Execute(DecalCachedChunk cachedChunk, DecalCulledChunk culledChunk, DecalDrawCallChunk drawCallChunk, int count) { }

	public float get_maxDrawDistance() { }

	public void set_maxDrawDistance(float value) { }

}

