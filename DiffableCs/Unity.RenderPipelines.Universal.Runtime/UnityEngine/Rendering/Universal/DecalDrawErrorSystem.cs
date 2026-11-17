namespace UnityEngine.Rendering.Universal;

internal class DecalDrawErrorSystem : DecalDrawSystem
{
	private DecalTechnique m_Technique; //Field offset: 0x40

	public DecalDrawErrorSystem(DecalEntityManager entityManager, DecalTechnique technique) { }

	protected override Material GetMaterial(DecalEntityChunk decalEntityChunk) { }

	protected override int GetPassIndex(DecalCachedChunk decalCachedChunk) { }

}

