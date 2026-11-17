namespace UnityEngine.Rendering;

internal struct SilhouettePlaneCache : IEnumerable<T>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_SrcOffset>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	private const int kMaxSilhouettePlanes = null; //Field offset: 0x0
	private NativeParallelHashMap<EntityId, int> m_SubViewIDToIndexMap; //Field offset: 0x0
	private NativeList<int> m_SlotFreeList; //Field offset: 0x10
	private NativeList<Slot> m_Slots; //Field offset: 0x18
	private NativeList<Plane> m_PlaneStorage; //Field offset: 0x20

	public void Dispose() { }

	public void FreeUnusedSlots(int frameIndex, int maximumAge) { }

	public NativeArray<Plane> GetSubArray(EntityId viewID) { }

	public void Init() { }

	public void Update(EntityId viewID, NativeArray<Plane> planes, int frameIndex) { }

}

