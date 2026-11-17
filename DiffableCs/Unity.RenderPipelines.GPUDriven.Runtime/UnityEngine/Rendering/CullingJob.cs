namespace UnityEngine.Rendering;

[BurstCompile]
internal struct CullingJob : IEnumerable<T>
{
	private struct EditorOnly
	{

		public void Dispose() { }

		public void Grow(int newCapacity) { }

		public void Initialize(int initCapacity) { }

		public void Remove(int index, int lastIndex) { }

		public void SetDefault(int index) { }

	}

	public const uint k_MeshLodCrossfadeActive = null; //Field offset: 0x0
	public const uint k_MeshLodCrossfadeSignBit = null; //Field offset: 0x0
	public const uint k_MeshLodCrossfadeBits = null; //Field offset: 0x0
	public const uint k_LODFadeOff = null; //Field offset: 0x0
	public const uint k_LODFadeZeroPacked = null; //Field offset: 0x0
	public const uint k_LODFadeIsSpeedTree = null; //Field offset: 0x0
	private const uint k_InvalidCrossFadeAndLevel = null; //Field offset: 0x0
	private const uint k_VisibilityMaskNotVisible = null; //Field offset: 0x0
	private const float k_SmallMeshTransitionWidth = null; //Field offset: 0x0
	[ReadOnly]
	public RenderWorld renderWorld; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<EntityId, MeshInfo> meshMap; //Field offset: 0x1D0
	[ReadOnly]
	public BinningConfig binningConfig; //Field offset: 0x1E0
	[ReadOnly]
	public BatchCullingViewType viewType; //Field offset: 0x1E8
	[ReadOnly]
	public float3 cameraPosition; //Field offset: 0x1EC
	[ReadOnly]
	public float sqrMeshLodSelectionConstant; //Field offset: 0x1F8
	[ReadOnly]
	public float sqrScreenRelativeMetric; //Field offset: 0x1FC
	[ReadOnly]
	public float minScreenRelativeHeight; //Field offset: 0x200
	[ReadOnly]
	public bool isOrtho; //Field offset: 0x204
	[ReadOnly]
	public bool cullLightmappedShadowCasters; //Field offset: 0x205
	[ReadOnly]
	public int maxLOD; //Field offset: 0x208
	[ReadOnly]
	public uint cullingLayerMask; //Field offset: 0x20C
	[ReadOnly]
	public ulong sceneCullingMask; //Field offset: 0x210
	[ReadOnly]
	public float3x3 worldToLightSpaceRotation; //Field offset: 0x218
	[ReadOnly]
	public bool animateCrossFades; //Field offset: 0x23C
	[ReadOnly]
	public NativeArray<PlanePacket4> frustumPlanePackets; //Field offset: 0x240
	[ReadOnly]
	public NativeArray<SplitInfo> frustumSplitInfos; //Field offset: 0x250
	[ReadOnly]
	public NativeArray<Plane> lightFacingFrustumPlanes; //Field offset: 0x260
	[ReadOnly]
	public NativeArray<SplitInfo> receiverSplitInfos; //Field offset: 0x270
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<LODGroupCullingData> lodGroupCullingData; //Field offset: 0x280
	[NativeDisableUnsafePtrRestriction]
	[ReadOnly]
	public nint occlusionBuffer; //Field offset: 0x288
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x290
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x2A0
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<byte> rendererCrossFadeValues; //Field offset: 0x2B0
	public PerCameraInstanceData perCameraInstanceData; //Field offset: 0x2C0

	private uint CalculateLODVisibility(int instanceIndex, bool smallMeshCulling) { }

	private uint CalculateVisibilityMask(int instanceIndex, ShadowCastingMode shadowCastingMode, bool affectsLightmaps) { }

	private uint ComputeMeshLODCrossfade(int instanceIndex, ref uint meshLodLevel) { }

	private uint ComputeMeshLODLevel(int instanceIndex, in MeshInfo mesh) { }

	private void EnforcePreviousFrameMeshLOD(int instanceIndex, ref uint meshLodLevel) { }

	public void Execute(int instanceIndex) { }

	private static uint PackFloatToUint8(float percent) { }

}

