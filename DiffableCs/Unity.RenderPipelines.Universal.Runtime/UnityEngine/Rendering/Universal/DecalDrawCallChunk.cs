namespace UnityEngine.Rendering.Universal;

internal class DecalDrawCallChunk : DecalChunk
{
	public NativeArray<float4x4> decalToWorlds; //Field offset: 0x28
	public NativeArray<float4x4> normalToDecals; //Field offset: 0x38
	public NativeArray<float> renderingLayerMasks; //Field offset: 0x48
	public NativeArray<DecalSubDrawCall> subCalls; //Field offset: 0x58
	public NativeArray<int> subCallCounts; //Field offset: 0x68

	public int subCallCount
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public DecalDrawCallChunk() { }

	public override void Dispose() { }

	public int get_subCallCount() { }

	public override void RemoveAtSwapBack(int entityIndex) { }

	public void set_subCallCount(int value) { }

	public override void SetCapacity(int newCapacity) { }

}

