namespace UnityEngine.Rendering.Universal;

internal class RTHandleResourcePool
{
	protected static int s_CurrentStaleResourceCount; //Field offset: 0x0
	protected static int s_StaleResourceLifetime; //Field offset: 0x4
	protected static int s_StaleResourceMaxCapacity; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resource", "frameIndex"})]
	protected Dictionary<int, SortedList<ulong, ValueTuple<RTHandle, int>>> m_ResourcePool; //Field offset: 0x10
	protected List<ulong> m_RemoveList; //Field offset: 0x18

	internal int staleResourceCapacity
	{
		 get { } //Length: 88
		 set { } //Length: 156
	}

	private static RTHandleResourcePool() { }

	public RTHandleResourcePool() { }

	internal bool AddResourceToPool(in TextureDesc texDesc, RTHandle resource, int currentFrameIndex) { }

	internal void Cleanup() { }

	internal static TextureDesc CreateTextureDesc(RenderTextureDescriptor desc, TextureSizeMode textureSizeMode = null, int anisoLevel = null, float mipMapBias = null, FilterMode filterMode = null, TextureWrapMode wrapMode = null, string name = null) { }

	internal int get_staleResourceCapacity() { }

	internal int GetHashCodeWithNameHash(in TextureDesc texDesc) { }

	internal void LogDebugInfo() { }

	internal void PurgeUnusedResources(int currentFrameIndex) { }

	internal void set_staleResourceCapacity(int value) { }

	protected static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex) { }

	internal bool TryGetResource(in TextureDesc texDesc, out RTHandle resource, bool usepool = null) { }

}

