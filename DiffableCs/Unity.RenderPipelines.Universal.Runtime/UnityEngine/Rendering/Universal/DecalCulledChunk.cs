namespace UnityEngine.Rendering.Universal;

internal class DecalCulledChunk : DecalChunk
{
	public Vector3 cameraPosition; //Field offset: 0x28
	public ulong sceneCullingMask; //Field offset: 0x38
	public int cullingMask; //Field offset: 0x40
	public CullingGroup cullingGroups; //Field offset: 0x48
	public int[] visibleDecalIndexArray; //Field offset: 0x50
	public NativeArray<int> visibleDecalIndices; //Field offset: 0x58
	public int visibleDecalCount; //Field offset: 0x68

	public DecalCulledChunk() { }

	public override void Dispose() { }

	public override void RemoveAtSwapBack(int entityIndex) { }

	public override void SetCapacity(int newCapacity) { }

}

