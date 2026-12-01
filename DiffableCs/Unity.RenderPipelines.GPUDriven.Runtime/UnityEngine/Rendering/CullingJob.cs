namespace UnityEngine.Rendering;

internal struct CullingJob : T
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
	public RenderWorld renderWorld; //Field offset: 0x0
	public NativeParallelHashMap<EntityId, MeshInfo> meshMap; //Field offset: 0x1D0
	public BinningConfig binningConfig; //Field offset: 0x1E0
	public BatchCullingViewType viewType; //Field offset: 0x1E8
	public float3 cameraPosition; //Field offset: 0x1EC
	public float sqrMeshLodSelectionConstant; //Field offset: 0x1F8
	public float sqrScreenRelativeMetric; //Field offset: 0x1FC
	public float minScreenRelativeHeight; //Field offset: 0x200
	public bool isOrtho; //Field offset: 0x204
	public bool cullLightmappedShadowCasters; //Field offset: 0x205
	public int maxLOD; //Field offset: 0x208
	public uint cullingLayerMask; //Field offset: 0x20C
	public ulong sceneCullingMask; //Field offset: 0x210
	public float3x3 worldToLightSpaceRotation; //Field offset: 0x218
	public bool animateCrossFades; //Field offset: 0x23C
	public NativeArray<PlanePacket4> frustumPlanePackets; //Field offset: 0x240
	public NativeArray<SplitInfo> frustumSplitInfos; //Field offset: 0x250
	public NativeArray<Plane> lightFacingFrustumPlanes; //Field offset: 0x260
	public NativeArray<SplitInfo> receiverSplitInfos; //Field offset: 0x270
	public NativeList<LODGroupCullingData> lodGroupCullingData; //Field offset: 0x280
	public nint occlusionBuffer; //Field offset: 0x288
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x290
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x2A0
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

