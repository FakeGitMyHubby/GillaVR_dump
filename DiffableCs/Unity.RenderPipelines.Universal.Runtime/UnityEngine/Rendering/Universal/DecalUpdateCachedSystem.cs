namespace UnityEngine.Rendering.Universal;

internal class DecalUpdateCachedSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<CombinedChunks> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Update>b__26_0(CombinedChunks a, CombinedChunks b) { }

	}

	private DecalEntityManager m_EntityManager; //Field offset: 0x10
	private ProfilingSampler m_Sampler; //Field offset: 0x18
	private ProfilingSampler m_SamplerJob; //Field offset: 0x20

	public DecalUpdateCachedSystem(DecalEntityManager entityManager) { }

	public void Execute() { }

	private void Execute(DecalEntityChunk entityChunk, DecalCachedChunk cachedChunk, int count) { }

}

