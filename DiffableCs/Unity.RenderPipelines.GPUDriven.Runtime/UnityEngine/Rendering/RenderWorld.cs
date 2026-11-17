namespace UnityEngine.Rendering;

internal struct RenderWorld : IEnumerable<T>
{
	internal static class FreeLODGroupData_00000152$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(in NativeArray<EntityId> destroyedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles) { }

	}

	public struct PerCameraInstanceData
	{
		public const int InvalidByteData = null; //Field offset: 0x0
		public NativeArray<byte> meshLods; //Field offset: 0x0
		public NativeArray<byte> crossFades; //Field offset: 0x10

		public bool IsCreated
		{
			 get { } //Length: 84
		}

		public PerCameraInstanceData(int length, Allocator allocator) { }

		public void Dispose(JobHandle jobHandle) { }

		public bool get_IsCreated() { }

	}

	private struct UnsafePerCameraInstanceData : T
	{
		public UnsafeList<byte> meshLods; //Field offset: 0x0
		public UnsafeList<byte> crossFades; //Field offset: 0x18

		public UnsafePerCameraInstanceData(int initCapacity, Allocator allocator) { }

		public void Dispose() { }

		public void Remove(int index, int lastIndex) { }

		public void Resize(int newCapacity) { }

		public PerCameraInstanceData ToPerCameraInstanceData(int instanceCount) { }

	}

	public static readonly EntityId DefaultMesh; //Field offset: 0x0
	private const int InvalidIndex = null; //Field offset: 0x0
	public static readonly ushort DefaultSubMeshStartIndex; //Field offset: 0x8
	public static readonly AABB DefaultLocalBounds; //Field offset: 0xC
	public static readonly InternalMeshRendererSettings DefaultRendererSettings; //Field offset: 0x24
	public static readonly InternalMeshLodRendererSettings DefaultMeshLodRendererSettings; //Field offset: 0x2C
	public static readonly int DefaultParentLODGroupID; //Field offset: 0x34
	public static readonly byte DefaultLODMask; //Field offset: 0x38
	public static readonly short DefaultLightmapIndex; //Field offset: 0x3A
	public static readonly int DefaultRendererPriority; //Field offset: 0x3C
	private NativeReference<int> m_InstancesCount; //Field offset: 0x0
	private NativeReference<int> m_TotalTreeCount; //Field offset: 0x10
	private NativeList<int> m_HandleToIndex; //Field offset: 0x20
	private NativeArray<InstanceHandle> m_IndexToHandle; //Field offset: 0x28
	private NativeArray<EntityId> m_InstanceIDs; //Field offset: 0x38
	private NativeArray<EmbeddedArray32<EntityId>> m_MaterialIDArrays; //Field offset: 0x48
	private NativeArray<EntityId> m_MeshIDs; //Field offset: 0x58
	private NativeArray<InternalMeshLodRendererSettings> m_MeshLodRendererSettings; //Field offset: 0x68
	private NativeArray<ushort> m_SubMeshStartIndices; //Field offset: 0x78
	private NativeArray<AABB> m_LocalAABBs; //Field offset: 0x88
	private NativeArray<InternalMeshRendererSettings> m_RendererSettings; //Field offset: 0x98
	private NativeArray<short> m_LightmapIndices; //Field offset: 0xA8
	private NativeArray<GPUInstanceIndex> m_LODGroupIndices; //Field offset: 0xB8
	private NativeArray<byte> m_LODMasks; //Field offset: 0xC8
	private NativeArray<int> m_RendererPriorities; //Field offset: 0xD8
	private NativeArray<InstanceGPUHandle> m_GPUHandles; //Field offset: 0xE8
	private ParallelBitArray m_LocalToWorldIsFlippedBits; //Field offset: 0xF8
	private NativeArray<AABB> m_WorldAABBs; //Field offset: 0x118
	private NativeArray<int> m_TetrahedronCacheIndices; //Field offset: 0x128
	private ParallelBitArray m_MovedInCurrentFrameBits; //Field offset: 0x138
	private ParallelBitArray m_MovedInPreviousFrameBits; //Field offset: 0x158
	private ParallelBitArray m_VisibleInPreviousFrameBits; //Field offset: 0x178
	private ParallelBitArray m_RenderingEnabled; //Field offset: 0x198
	private EditorOnly m_EditorOnly; //Field offset: 0x1B8
	private NativeParallelHashMap<EntityId, UnsafePerCameraInstanceData> m_PerCameraInstanceDataMap; //Field offset: 0x1C0

	public UnsafeAtomicCounter32 atomicTotalTreeCount
	{
		 get { } //Length: 60
	}

	public int cameraCount
	{
		 get { } //Length: 72
	}

	public NativeArray<InstanceGPUHandle> gpuHandles
	{
		 get { } //Length: 124
	}

	public int handleCount
	{
		 get { } //Length: 96
	}

	public NativeArray<InstanceHandle> indexToHandle
	{
		 get { } //Length: 124
	}

	public int instanceCount
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public NativeArray<EntityId> instanceIDs
	{
		 get { } //Length: 124
	}

	public NativeArray<short> lightmapIndices
	{
		 get { } //Length: 124
	}

	public NativeArray<AABB> localAABBs
	{
		 get { } //Length: 124
	}

	public ParallelBitArray localToWorldIsFlippedBits
	{
		 get { } //Length: 136
	}

	public NativeArray<GPUInstanceIndex> lodGroupIndices
	{
		 get { } //Length: 124
	}

	public NativeArray<byte> lodMasks
	{
		 get { } //Length: 124
	}

	public NativeArray<EmbeddedArray32<EntityId>> materialIDArrays
	{
		 get { } //Length: 124
	}

	public NativeArray<EntityId> meshIDs
	{
		 get { } //Length: 124
	}

	public NativeArray<InternalMeshLodRendererSettings> meshLodRendererSettings
	{
		 get { } //Length: 124
	}

	public ParallelBitArray movedInCurrentFrameBits
	{
		 get { } //Length: 136
	}

	public ParallelBitArray movedInPreviousFrameBits
	{
		 get { } //Length: 136
	}

	public NativeArray<int> rendererPriorities
	{
		 get { } //Length: 124
	}

	public NativeArray<InternalMeshRendererSettings> rendererSettings
	{
		 get { } //Length: 124
	}

	public ParallelBitArray renderingEnabled
	{
		 get { } //Length: 136
	}

	public NativeArray<ushort> subMeshStartIndices
	{
		 get { } //Length: 124
	}

	public NativeArray<int> tetrahedronCacheIndices
	{
		 get { } //Length: 124
	}

	public int totalTreeCount
	{
		 get { } //Length: 72
	}

	public ParallelBitArray visibleInPreviousFrameBits
	{
		 get { } //Length: 136
	}

	public NativeArray<AABB> worldAABBs
	{
		 get { } //Length: 124
	}

	private static RenderWorld() { }

	public void AddCameras(NativeArray<EntityId> cameraIDs) { }

	public int AddInstanceNoGrow(InstanceHandle instance) { }

	private int AddUninitialized(InstanceHandle instance) { }

	public void Dispose() { }

	public void EnsureFreeCapacity(int instancesCount) { }

	public UnsafeAtomicCounter32 get_atomicTotalTreeCount() { }

	public int get_cameraCount() { }

	public NativeArray<InstanceGPUHandle> get_gpuHandles() { }

	public int get_handleCount() { }

	public NativeArray<InstanceHandle> get_indexToHandle() { }

	public int get_instanceCount() { }

	public NativeArray<EntityId> get_instanceIDs() { }

	public NativeArray<short> get_lightmapIndices() { }

	public NativeArray<AABB> get_localAABBs() { }

	public ParallelBitArray get_localToWorldIsFlippedBits() { }

	public NativeArray<GPUInstanceIndex> get_lodGroupIndices() { }

	public NativeArray<byte> get_lodMasks() { }

	public NativeArray<EmbeddedArray32<EntityId>> get_materialIDArrays() { }

	public NativeArray<EntityId> get_meshIDs() { }

	public NativeArray<InternalMeshLodRendererSettings> get_meshLodRendererSettings() { }

	public ParallelBitArray get_movedInCurrentFrameBits() { }

	public ParallelBitArray get_movedInPreviousFrameBits() { }

	public NativeArray<int> get_rendererPriorities() { }

	public NativeArray<InternalMeshRendererSettings> get_rendererSettings() { }

	public ParallelBitArray get_renderingEnabled() { }

	public NativeArray<ushort> get_subMeshStartIndices() { }

	public NativeArray<int> get_tetrahedronCacheIndices() { }

	public int get_totalTreeCount() { }

	public ParallelBitArray get_visibleInPreviousFrameBits() { }

	public NativeArray<AABB> get_worldAABBs() { }

	public int GetFreeCapacity() { }

	public int GetInstanceCapacity() { }

	public PerCameraInstanceData GetPerCameraInstanceData(EntityId cameraID) { }

	private void Grow(int newCapacity) { }

	public int HandleToIndex(InstanceHandle instance) { }

	public InstanceHandle IndexToHanle(int index) { }

	public void Initialize(int initCapacity) { }

	private void InitializeInstance(int instanceIndex) { }

	public bool IsFreeInstanceHandle(InstanceHandle instance) { }

	public bool IsValidIndex(int index) { }

	public bool IsValidInstance(InstanceHandle instance) { }

	public void RemoveCameras(NativeArray<EntityId> cameraIDs) { }

	public void RemoveInstance(InstanceHandle instance) { }

	public void ResetInstance(int instanceIndex) { }

	private void set_instanceCount(int value) { }

	public bool TryGetPerCameraInstanceData(EntityId cameraID, out PerCameraInstanceData perCameraInstanceData) { }

}

