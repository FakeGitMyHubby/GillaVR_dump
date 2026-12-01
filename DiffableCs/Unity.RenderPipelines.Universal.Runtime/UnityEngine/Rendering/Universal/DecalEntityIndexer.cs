namespace UnityEngine.Rendering.Universal;

internal class DecalEntityIndexer
{
	private struct DrawCallJob : T
	{
		public NativeArray<float4x4> decalToWorlds; //Field offset: 0x0
		public NativeArray<float4x4> normalToWorlds; //Field offset: 0x10
		public NativeArray<float4x4> sizeOffsets; //Field offset: 0x20
		public NativeArray<float2> drawDistances; //Field offset: 0x30
		public NativeArray<float2> angleFades; //Field offset: 0x40
		public NativeArray<float4> uvScaleBiases; //Field offset: 0x50
		public NativeArray<int> layerMasks; //Field offset: 0x60
		public NativeArray<ulong> sceneLayerMasks; //Field offset: 0x70
		public NativeArray<float> fadeFactors; //Field offset: 0x80
		public NativeArray<BoundingSphere> boundingSpheres; //Field offset: 0x90
		public NativeArray<uint> renderingLayerMasks; //Field offset: 0xA0
		public Vector3 cameraPosition; //Field offset: 0xB0
		public ulong sceneCullingMask; //Field offset: 0xC0
		public int cullingMask; //Field offset: 0xC8
		public NativeArray<int> visibleDecalIndices; //Field offset: 0xD0
		public int visibleDecalCount; //Field offset: 0xE0
		public float maxDrawDistance; //Field offset: 0xE4
		public NativeArray<float4x4> decalToWorldsDraw; //Field offset: 0xE8
		public NativeArray<float4x4> normalToDecalsDraw; //Field offset: 0xF8
		public NativeArray<float> renderingLayerMasksDraw; //Field offset: 0x108
		public NativeArray<DecalSubDrawCall> subCalls; //Field offset: 0x118
		public NativeArray<int> subCallCount; //Field offset: 0x128

		public void Execute() { }

	}

	private List<DecalEntityItem> m_Entities; //Field offset: 0x10
	private Queue<int> m_FreeIndices; //Field offset: 0x18

	public DecalEntityIndexer() { }

	public void Clear() { }

	public DecalEntity CreateDecalEntity(int arrayIndex, int chunkIndex) { }

	public void DestroyDecalEntity(DecalEntity decalEntity) { }

	public DecalEntityItem GetItem(DecalEntity decalEntity) { }

	public bool IsValid(DecalEntity decalEntity) { }

	public void RemapChunkIndices(List<int> remaper) { }

	public void UpdateIndex(DecalEntity decalEntity, int newArrayIndex) { }

}

