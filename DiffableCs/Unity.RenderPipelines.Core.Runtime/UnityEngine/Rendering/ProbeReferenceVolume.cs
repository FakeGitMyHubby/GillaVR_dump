namespace UnityEngine.Rendering;

public class ProbeReferenceVolume
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__43_1; //Field offset: 0x8
		public static Func<float> <>9__43_8; //Field offset: 0x10
		public static Func<float> <>9__43_18; //Field offset: 0x18
		public static Func<float> <>9__43_19; //Field offset: 0x20
		public static Func<int> <>9__43_25; //Field offset: 0x28
		public static Func<int> <>9__43_29; //Field offset: 0x30
		public static Func<float> <>9__43_36; //Field offset: 0x38
		public static Func<float> <>9__43_37; //Field offset: 0x40
		public static Func<float> <>9__43_45; //Field offset: 0x48
		public static Func<float> <>9__43_46; //Field offset: 0x50
		public static Func<float> <>9__43_50; //Field offset: 0x58
		public static Func<bool> <>9__43_60; //Field offset: 0x60
		public static Action<bool> <>9__43_61; //Field offset: 0x68
		public static Func<bool> <>9__43_62; //Field offset: 0x70
		public static Func<int> <>9__43_63; //Field offset: 0x78
		public static Action<int> <>9__43_64; //Field offset: 0x80
		public static Func<int> <>9__43_65; //Field offset: 0x88
		public static Func<int> <>9__43_66; //Field offset: 0x90
		public static Func<object> <>9__43_70; //Field offset: 0x98
		public static Func<int> <>9__43_76; //Field offset: 0xA0
		public static Action<int> <>9__43_77; //Field offset: 0xA8
		public static Func<int> <>9__43_78; //Field offset: 0xB0
		public static Func<float> <>9__43_79; //Field offset: 0xB8
		public static Action<float> <>9__43_80; //Field offset: 0xC0
		public static Func<float> <>9__43_81; //Field offset: 0xC8
		public static Func<float> <>9__43_82; //Field offset: 0xD0
		public static Func<float> <>9__43_87; //Field offset: 0xD8
		public static Action<float> <>9__43_88; //Field offset: 0xE0
		public static Func<float> <>9__43_89; //Field offset: 0xE8
		public static Func<float> <>9__43_90; //Field offset: 0xF0
		public static BaseRenderFunc<RenderFragmentationOverlayPassData, UnsafeGraphContext> <>9__46_0; //Field offset: 0xF8
		public static UnityAction<CellStreamingRequest> <>9__111_0; //Field offset: 0x100
		public static UnityAction<CellStreamingRequest> <>9__298_0; //Field offset: 0x108
		public static UnityAction<Cell> <>9__298_1; //Field offset: 0x110

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__298_0(CellStreamingRequest val) { }

		internal void <.ctor>b__298_1(Cell x) { }

		internal void <CleanupStreaming>b__111_0(CellStreamingRequest val) { }

		internal bool <RegisterDebug>b__43_1() { }

		internal float <RegisterDebug>b__43_18() { }

		internal float <RegisterDebug>b__43_19() { }

		internal int <RegisterDebug>b__43_25() { }

		internal int <RegisterDebug>b__43_29() { }

		internal float <RegisterDebug>b__43_36() { }

		internal float <RegisterDebug>b__43_37() { }

		internal float <RegisterDebug>b__43_45() { }

		internal float <RegisterDebug>b__43_46() { }

		internal float <RegisterDebug>b__43_50() { }

		internal bool <RegisterDebug>b__43_60() { }

		internal void <RegisterDebug>b__43_61(bool value) { }

		internal bool <RegisterDebug>b__43_62() { }

		internal int <RegisterDebug>b__43_63() { }

		internal void <RegisterDebug>b__43_64(int value) { }

		internal int <RegisterDebug>b__43_65() { }

		internal int <RegisterDebug>b__43_66() { }

		internal object <RegisterDebug>b__43_70() { }

		internal int <RegisterDebug>b__43_76() { }

		internal void <RegisterDebug>b__43_77(int value) { }

		internal int <RegisterDebug>b__43_78() { }

		internal float <RegisterDebug>b__43_79() { }

		internal float <RegisterDebug>b__43_8() { }

		internal void <RegisterDebug>b__43_80(float value) { }

		internal float <RegisterDebug>b__43_81() { }

		internal float <RegisterDebug>b__43_82() { }

		internal float <RegisterDebug>b__43_87() { }

		internal void <RegisterDebug>b__43_88(float value) { }

		internal float <RegisterDebug>b__43_89() { }

		internal float <RegisterDebug>b__43_90() { }

		internal void <RenderFragmentationOverlay>b__46_0(RenderFragmentationOverlayPassData data, UnsafeGraphContext ctx) { }

	}

	internal struct BufferLayoutBuilder
	{
		private int _Offset; //Field offset: 0x0

		public BufferLayoutBuilder(int initialOffset = null) { }

		public int AddBlock(int blockSize) { }

	}

	[DebuggerDisplay("Index = {desc.index} Loaded = {loaded}")]
	internal class Cell : T8
	{
		public CellDesc desc; //Field offset: 0x10
		public CellData data; //Field offset: 0x18
		public CellPoolInfo poolInfo; //Field offset: 0x20
		public CellIndexInfo indexInfo; //Field offset: 0x28
		public CellBlendingInfo blendingInfo; //Field offset: 0x30
		public CellStreamingInfo streamingInfo; //Field offset: 0x38
		public int referenceCount; //Field offset: 0x40
		public bool loaded; //Field offset: 0x44
		public PerScenarioData scenario0; //Field offset: 0x48
		public PerScenarioData scenario1; //Field offset: 0xC8
		public bool hasTwoScenarios; //Field offset: 0x148
		public CellInstancedDebugProbes debugProbes; //Field offset: 0x150

		public Cell() { }

		public void Clear() { }

		public int CompareTo(Cell other) { }

		public bool UpdateCellScenarioData(string scenario0, string scenario1) { }

	}

	internal class CellBlendingInfo
	{
		public List<BrickChunkAlloc> chunkList; //Field offset: 0x10
		public float blendingScore; //Field offset: 0x18
		public float blendingFactor; //Field offset: 0x1C
		public bool blending; //Field offset: 0x20

		public CellBlendingInfo() { }

		public void Clear() { }

		public void ForceReupload() { }

		public bool IsUpToDate() { }

		public void MarkUpToDate() { }

		public void Prioritize() { }

		public bool ShouldPrioritize() { }

		public bool ShouldReupload() { }

	}

	internal class CellData
	{
		public delegate OnStreamingCompleteDelegate
		{

			public OnStreamingCompleteDelegate(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(CellStreamingRequest request, CommandBuffer cmd, AsyncCallback callback, object object) { }

			public virtual void EndInvoke(IAsyncResult result) { }

			public virtual void Invoke(CellStreamingRequest request, CommandBuffer cmd) { }

		}

		public NativeArray<byte> validityNeighMaskData; //Field offset: 0x10
		[CompilerGenerated]
		private NativeArray<ushort> <skyOcclusionDataL0L1>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private NativeArray<byte> <skyShadingDirectionIndices>k__BackingField; //Field offset: 0x30
		public Dictionary<string, PerScenarioData> scenarios; //Field offset: 0x40
		[CompilerGenerated]
		private NativeArray<Brick> <bricks>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		private NativeArray<Vector3> <probePositions>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private NativeArray<float> <touchupVolumeInteraction>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private NativeArray<Vector3> <offsetVectors>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		private NativeArray<float> <validity>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private NativeArray<byte> <layer>k__BackingField; //Field offset: 0x98

		public NativeArray<Brick> bricks
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<byte> layer
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<Vector3> offsetVectors
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<Vector3> probePositions
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<ushort> skyOcclusionDataL0L1
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<byte> skyShadingDirectionIndices
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<float> touchupVolumeInteraction
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public NativeArray<float> validity
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public CellData() { }

		public void Cleanup(bool cleanScenarioList) { }

		public void CleanupPerScenarioData(in PerScenarioData data) { }

		[CompilerGenerated]
		public NativeArray<Brick> get_bricks() { }

		[CompilerGenerated]
		public NativeArray<byte> get_layer() { }

		[CompilerGenerated]
		public NativeArray<Vector3> get_offsetVectors() { }

		[CompilerGenerated]
		public NativeArray<Vector3> get_probePositions() { }

		[CompilerGenerated]
		public NativeArray<ushort> get_skyOcclusionDataL0L1() { }

		[CompilerGenerated]
		public NativeArray<byte> get_skyShadingDirectionIndices() { }

		[CompilerGenerated]
		public NativeArray<float> get_touchupVolumeInteraction() { }

		[CompilerGenerated]
		public NativeArray<float> get_validity() { }

		[CompilerGenerated]
		internal void set_bricks(NativeArray<Brick> value) { }

		[CompilerGenerated]
		internal void set_layer(NativeArray<byte> value) { }

		[CompilerGenerated]
		internal void set_offsetVectors(NativeArray<Vector3> value) { }

		[CompilerGenerated]
		internal void set_probePositions(NativeArray<Vector3> value) { }

		[CompilerGenerated]
		internal void set_skyOcclusionDataL0L1(NativeArray<ushort> value) { }

		[CompilerGenerated]
		internal void set_skyShadingDirectionIndices(NativeArray<byte> value) { }

		[CompilerGenerated]
		internal void set_touchupVolumeInteraction(NativeArray<float> value) { }

		[CompilerGenerated]
		internal void set_validity(NativeArray<float> value) { }

	}

	internal class CellDesc
	{
		public Vector3Int position; //Field offset: 0x10
		public int index; //Field offset: 0x1C
		public int probeCount; //Field offset: 0x20
		public int minSubdiv; //Field offset: 0x24
		public int indexChunkCount; //Field offset: 0x28
		public int shChunkCount; //Field offset: 0x2C
		public int bricksCount; //Field offset: 0x30
		public IndirectionEntryInfo[] indirectionEntryInfo; //Field offset: 0x38

		public CellDesc() { }

		public override string ToString() { }

	}

	internal class CellIndexInfo
	{
		public int[] flatIndicesInGlobalIndirection; //Field offset: 0x10
		public CellIndexUpdateInfo updateInfo; //Field offset: 0x18
		public bool indexUpdated; //Field offset: 0x20
		public IndirectionEntryInfo[] indirectionEntryInfo; //Field offset: 0x28
		public int indexChunkCount; //Field offset: 0x30

		public CellIndexInfo() { }

		public void Clear() { }

	}

	internal class CellInstancedDebugProbes
	{
		public List<Matrix4x4[]> probeBuffers; //Field offset: 0x10
		public List<Matrix4x4[]> offsetBuffers; //Field offset: 0x18
		public List<MaterialPropertyBlock> props; //Field offset: 0x20

		public CellInstancedDebugProbes() { }

	}

	internal class CellPoolInfo
	{
		public List<BrickChunkAlloc> chunkList; //Field offset: 0x10
		public int shChunkCount; //Field offset: 0x18

		public CellPoolInfo() { }

		public void Clear() { }

	}

	internal class CellStreamingInfo
	{
		public CellStreamingRequest request; //Field offset: 0x10
		public CellStreamingRequest blendingRequest0; //Field offset: 0x18
		public CellStreamingRequest blendingRequest1; //Field offset: 0x20
		public float streamingScore; //Field offset: 0x28

		public CellStreamingInfo() { }

		public void Clear() { }

		public bool IsBlendingStreaming() { }

		public bool IsStreaming() { }

	}

	[DebuggerDisplay("Index = {cell.desc.index} State = {state}")]
	internal class CellStreamingRequest
	{
		internal struct IndexMetaData
		{
			private static uint[] s_PackedValues; //Field offset: 0x0
			internal Vector3Int minLocalIdx; //Field offset: 0x0
			internal Vector3Int maxLocalIdxPlusOne; //Field offset: 0xC
			internal int firstChunkIndex; //Field offset: 0x18
			internal int minSubdiv; //Field offset: 0x1C

			private static IndexMetaData() { }

			internal void Pack(out uint[] vals) { }

		}

		public enum State : int
		{
			Pending = null,
			Active = null,
			Canceled = null,
			Invalid = null,
			Complete = null,
		}

		[CompilerGenerated]
		private Cell <cell>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private State <state>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private CellStreamingScratchBuffer <scratchBuffer>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private CellStreamingScratchBufferLayout <scratchBufferLayout>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private PerScenarioDataInfo <scenarioData>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		private int <poolIndex>k__BackingField; //Field offset: 0xA0
		[CompilerGenerated]
		private bool <streamSharedData>k__BackingField; //Field offset: 0xA4
		public OnStreamingCompleteDelegate onStreamingComplete; //Field offset: 0xA8
		public DiskStreamingRequest cellDataStreamingRequest; //Field offset: 0xB0
		public DiskStreamingRequest cellOptionalDataStreamingRequest; //Field offset: 0xB8
		public DiskStreamingRequest cellSharedDataStreamingRequest; //Field offset: 0xC0
		public DiskStreamingRequest cellProbeOcclusionDataStreamingRequest; //Field offset: 0xC8
		public DiskStreamingRequest brickStreamingRequest; //Field offset: 0xD0
		public DiskStreamingRequest supportStreamingRequest; //Field offset: 0xD8
		public int bytesWritten; //Field offset: 0xE0

		public Cell cell
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int poolIndex
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public PerScenarioDataInfo scenarioData
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public CellStreamingScratchBuffer scratchBuffer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public CellStreamingScratchBufferLayout scratchBufferLayout
		{
			[CompilerGenerated]
			 get { } //Length: 16
			[CompilerGenerated]
			 set { } //Length: 12
		}

		public State state
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool streamSharedData
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public CellStreamingRequest() { }

		public void Cancel() { }

		public void Clear() { }

		public void Dispose() { }

		[CompilerGenerated]
		public Cell get_cell() { }

		[CompilerGenerated]
		public int get_poolIndex() { }

		[CompilerGenerated]
		public PerScenarioDataInfo get_scenarioData() { }

		[CompilerGenerated]
		public CellStreamingScratchBuffer get_scratchBuffer() { }

		[CompilerGenerated]
		public CellStreamingScratchBufferLayout get_scratchBufferLayout() { }

		[CompilerGenerated]
		public State get_state() { }

		[CompilerGenerated]
		public bool get_streamSharedData() { }

		public bool IsStreaming() { }

		public void Reset() { }

		[CompilerGenerated]
		public void set_cell(Cell value) { }

		[CompilerGenerated]
		public void set_poolIndex(int value) { }

		[CompilerGenerated]
		public void set_scenarioData(PerScenarioDataInfo value) { }

		[CompilerGenerated]
		public void set_scratchBuffer(CellStreamingScratchBuffer value) { }

		[CompilerGenerated]
		public void set_scratchBufferLayout(CellStreamingScratchBufferLayout value) { }

		[CompilerGenerated]
		public void set_state(State value) { }

		[CompilerGenerated]
		public void set_streamSharedData(bool value) { }

		public bool UpdateRequestState(DiskStreamingRequest request, ref bool isComplete) { }

		public void UpdateState() { }

		public void WaitAll() { }

	}

	internal class CellStreamingScratchBuffer
	{
		public NativeArray<byte> stagingBuffer; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <chunkCount>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <chunkSize>k__BackingField; //Field offset: 0x24
		private int m_CurrentBuffer; //Field offset: 0x28
		private GraphicsBuffer[] m_GraphicsBuffers; //Field offset: 0x30

		public GraphicsBuffer buffer
		{
			 get { } //Length: 52
		}

		public int chunkCount
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public int chunkSize
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public CellStreamingScratchBuffer(int chunkCount, int chunkSize, bool allocateGraphicsBuffers) { }

		public void Dispose() { }

		public GraphicsBuffer get_buffer() { }

		[CompilerGenerated]
		public int get_chunkCount() { }

		[CompilerGenerated]
		public int get_chunkSize() { }

		public void Swap() { }

	}

	[GenerateHLSL(0, True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@9fe9377312a8\\Runtime\\Lighting\\ProbeVolume\\ProbeReferenceVolume.Streaming.cs", needAccessors = False, generateCBuffer = True)]
	internal struct CellStreamingScratchBufferLayout
	{
		public int _SharedDestChunksOffset; //Field offset: 0x0
		public int _L0L1rxOffset; //Field offset: 0x4
		public int _L1GryOffset; //Field offset: 0x8
		public int _L1BrzOffset; //Field offset: 0xC
		public int _ValidityOffset; //Field offset: 0x10
		public int _ProbeOcclusionOffset; //Field offset: 0x14
		public int _SkyOcclusionOffset; //Field offset: 0x18
		public int _SkyShadingDirectionOffset; //Field offset: 0x1C
		public int _L2_0Offset; //Field offset: 0x20
		public int _L2_1Offset; //Field offset: 0x24
		public int _L2_2Offset; //Field offset: 0x28
		public int _L2_3Offset; //Field offset: 0x2C
		public int _L0Size; //Field offset: 0x30
		public int _L0ProbeSize; //Field offset: 0x34
		public int _L1Size; //Field offset: 0x38
		public int _L1ProbeSize; //Field offset: 0x3C
		public int _ValiditySize; //Field offset: 0x40
		public int _ValidityProbeSize; //Field offset: 0x44
		public int _ProbeOcclusionSize; //Field offset: 0x48
		public int _ProbeOcclusionProbeSize; //Field offset: 0x4C
		public int _SkyOcclusionSize; //Field offset: 0x50
		public int _SkyOcclusionProbeSize; //Field offset: 0x54
		public int _SkyShadingDirectionSize; //Field offset: 0x58
		public int _SkyShadingDirectionProbeSize; //Field offset: 0x5C
		public int _L2Size; //Field offset: 0x60
		public int _L2ProbeSize; //Field offset: 0x64
		public int _ProbeCountInChunkLine; //Field offset: 0x68
		public int _ProbeCountInChunkSlice; //Field offset: 0x6C

	}

	internal class DiskStreamingRequest
	{
		private ReadHandle m_ReadHandle; //Field offset: 0x10
		private ReadCommandArray m_ReadCommandArray; //Field offset: 0x20
		private NativeArray<ReadCommand> m_ReadCommandBuffer; //Field offset: 0x30
		private int m_BytesWritten; //Field offset: 0x40

		public DiskStreamingRequest(int maxRequestCount) { }

		public void AddReadCommand(int offset, int size, byte* dest) { }

		public void Cancel() { }

		public void Clear() { }

		public void Dispose() { }

		public ReadStatus GetStatus() { }

		public int RunCommands(FileHandle file) { }

		public void Wait() { }

	}

	public struct ExtraDataActionInput
	{

	}

	internal struct IndirectionEntryInfo
	{
		public Vector3Int positionInBricks; //Field offset: 0x0
		public int minSubdiv; //Field offset: 0xC
		public Vector3Int minBrickPos; //Field offset: 0x10
		public Vector3Int maxBrickPosPlusOne; //Field offset: 0x1C
		public bool hasMinMax; //Field offset: 0x28
		public bool hasOnlyBiggerBricks; //Field offset: 0x29

	}

	public struct PerScenarioData
	{
		public NativeArray<ushort> shL0L1RxData; //Field offset: 0x0
		public NativeArray<byte> shL1GL1RyData; //Field offset: 0x10
		public NativeArray<byte> shL1BL1RzData; //Field offset: 0x20
		public NativeArray<byte> shL2Data_0; //Field offset: 0x30
		public NativeArray<byte> shL2Data_1; //Field offset: 0x40
		public NativeArray<byte> shL2Data_2; //Field offset: 0x50
		public NativeArray<byte> shL2Data_3; //Field offset: 0x60
		public NativeArray<byte> probeOcclusion; //Field offset: 0x70

	}

	internal struct RefVolTransform
	{
		public Vector3 posWS; //Field offset: 0x0
		public Quaternion rot; //Field offset: 0xC
		public float scale; //Field offset: 0x1C

	}

	private class RenderFragmentationOverlayPassData
	{
		public Material debugFragmentationMaterial; //Field offset: 0x10
		public DebugOverlay debugOverlay; //Field offset: 0x18
		public int chunkCount; //Field offset: 0x20
		public ComputeBuffer debugFragmentationData; //Field offset: 0x28
		public TextureHandle colorBuffer; //Field offset: 0x30
		public TextureHandle depthBuffer; //Field offset: 0x40

		public RenderFragmentationOverlayPassData() { }

	}

	public struct RuntimeResources
	{
		public ComputeBuffer index; //Field offset: 0x0
		public ComputeBuffer cellIndices; //Field offset: 0x8
		public RenderTexture L0_L1rx; //Field offset: 0x10
		public RenderTexture L1_G_ry; //Field offset: 0x18
		public RenderTexture L1_B_rz; //Field offset: 0x20
		public RenderTexture L2_0; //Field offset: 0x28
		public RenderTexture L2_1; //Field offset: 0x30
		public RenderTexture L2_2; //Field offset: 0x38
		public RenderTexture L2_3; //Field offset: 0x40
		public RenderTexture ProbeOcclusion; //Field offset: 0x48
		public RenderTexture Validity; //Field offset: 0x50
		public RenderTexture SkyOcclusionL0L1; //Field offset: 0x58
		public RenderTexture SkyShadingDirectionIndices; //Field offset: 0x60
		public ComputeBuffer SkyPrecomputedDirections; //Field offset: 0x68
		public ComputeBuffer QualityLeakReductionData; //Field offset: 0x70

	}

	internal static class ShaderIDs
	{
		public static readonly int _APVResIndex; //Field offset: 0x0
		public static readonly int _APVResCellIndices; //Field offset: 0x4
		public static readonly int _APVResL0_L1Rx; //Field offset: 0x8
		public static readonly int _APVResL1G_L1Ry; //Field offset: 0xC
		public static readonly int _APVResL1B_L1Rz; //Field offset: 0x10
		public static readonly int _APVResL2_0; //Field offset: 0x14
		public static readonly int _APVResL2_1; //Field offset: 0x18
		public static readonly int _APVResL2_2; //Field offset: 0x1C
		public static readonly int _APVResL2_3; //Field offset: 0x20
		public static readonly int _APVProbeOcclusion; //Field offset: 0x24
		public static readonly int _APVResValidity; //Field offset: 0x28
		public static readonly int _SkyOcclusionTexL0L1; //Field offset: 0x2C
		public static readonly int _SkyShadingDirectionIndicesTex; //Field offset: 0x30
		public static readonly int _SkyPrecomputedDirections; //Field offset: 0x34
		public static readonly int _AntiLeakData; //Field offset: 0x38

		private static ShaderIDs() { }

	}

	internal struct Volume : T
	{
		internal Vector3 corner; //Field offset: 0x0
		internal Vector3 X; //Field offset: 0xC
		internal Vector3 Y; //Field offset: 0x18
		internal Vector3 Z; //Field offset: 0x24
		internal float maxSubdivisionMultiplier; //Field offset: 0x30
		internal float minSubdivisionMultiplier; //Field offset: 0x34

		public Volume(Matrix4x4 trs, float maxSubdivision, float minSubdivision) { }

		public Volume(Vector3 corner, Vector3 X, Vector3 Y, Vector3 Z, float maxSubdivision = null, float minSubdivision = null) { }

		public Volume(Volume copy) { }

		public Volume(Bounds bounds) { }

		public Bounds CalculateAABB() { }

		public void CalculateCenterAndSize(out Vector3 center, out Vector3 size) { }

		public bool Equals(Volume other) { }

		public override string ToString() { }

		public void Transform(Matrix4x4 trs) { }

	}

	private const int kProbesPerBatch = null; //Field offset: 0x0
	public static readonly string k_DebugPanelName; //Field offset: 0x0
	private const float kIndexFragmentationThreshold = null; //Field offset: 0x0
	private const int kMaxCellLoadedPerFrame = null; //Field offset: 0x0
	internal static ProbeSamplingDebugData probeSamplingDebugData; //Field offset: 0x8
	private static Vector4[] s_BoundsArray; //Field offset: 0x10
	private static SortComparer<Cell> s_BlendingComparer; //Field offset: 0x18
	private static SortComparer<Cell> s_DefragComparer; //Field offset: 0x20
	internal static string defaultLightingScenario; //Field offset: 0x28
	private static ProbeReferenceVolume s_Instance; //Field offset: 0x30
	private ComputeBuffer m_EmptyIndexBuffer; //Field offset: 0x10
	[CompilerGenerated]
	private ProbeVolumeDebug <probeVolumeDebug>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Color[] <subdivisionDebugColors>k__BackingField; //Field offset: 0x20
	private Mesh m_DebugMesh; //Field offset: 0x28
	private Widget[] m_DebugItems; //Field offset: 0x30
	private Material m_DebugMaterial; //Field offset: 0x38
	private Mesh m_DebugProbeSamplingMesh; //Field offset: 0x40
	private Material m_ProbeSamplingDebugMaterial; //Field offset: 0x48
	private Material m_ProbeSamplingDebugMaterial02; //Field offset: 0x50
	private Texture m_DisplayNumbersTexture; //Field offset: 0x58
	private Mesh m_DebugOffsetMesh; //Field offset: 0x60
	private Material m_DebugOffsetMaterial; //Field offset: 0x68
	private Material m_DebugFragmentationMaterial; //Field offset: 0x70
	private Plane[] m_DebugFrustumPlanes; //Field offset: 0x78
	private GUIContent[] m_DebugScenarioNames; //Field offset: 0x80
	private int[] m_DebugScenarioValues; //Field offset: 0x88
	private string m_DebugActiveSceneGUID; //Field offset: 0x90
	private string m_DebugActiveScenario; //Field offset: 0x98
	private EnumField m_DebugScenarioField; //Field offset: 0xA0
	internal Dictionary<Bounds, Brick[]> realtimeSubdivisionInfo; //Field offset: 0xA8
	private bool m_MaxSubdivVisualizedIsMaxAvailable; //Field offset: 0xB0
	private bool m_LoadMaxCellsPerFrame; //Field offset: 0xB1
	private int m_NumberOfCellsLoadedPerFrame; //Field offset: 0xB4
	private int m_NumberOfCellsBlendedPerFrame; //Field offset: 0xB8
	private float m_TurnoverRate; //Field offset: 0xBC
	private DynamicArray<Cell> m_LoadedCells; //Field offset: 0xC0
	private DynamicArray<Cell> m_ToBeLoadedCells; //Field offset: 0xC8
	private DynamicArray<Cell> m_WorseLoadedCells; //Field offset: 0xD0
	private DynamicArray<Cell> m_BestToBeLoadedCells; //Field offset: 0xD8
	private DynamicArray<Cell> m_TempCellToLoadList; //Field offset: 0xE0
	private DynamicArray<Cell> m_TempCellToUnloadList; //Field offset: 0xE8
	private DynamicArray<Cell> m_LoadedBlendingCells; //Field offset: 0xF0
	private DynamicArray<Cell> m_ToBeLoadedBlendingCells; //Field offset: 0xF8
	private DynamicArray<Cell> m_TempBlendingCellToLoadList; //Field offset: 0x100
	private DynamicArray<Cell> m_TempBlendingCellToUnloadList; //Field offset: 0x108
	private Vector3 m_FrozenCameraPosition; //Field offset: 0x110
	private Vector3 m_FrozenCameraDirection; //Field offset: 0x11C
	private bool m_IndexDefragmentationInProgress; //Field offset: 0x128
	private ProbeBrickIndex m_DefragIndex; //Field offset: 0x130
	private ProbeGlobalIndirection m_DefragCellIndices; //Field offset: 0x138
	private DynamicArray<Cell> m_IndexDefragCells; //Field offset: 0x140
	private DynamicArray<Cell> m_TempIndexDefragCells; //Field offset: 0x148
	internal float minStreamingScore; //Field offset: 0x150
	internal float maxStreamingScore; //Field offset: 0x154
	private Queue<CellStreamingRequest> m_StreamingQueue; //Field offset: 0x158
	private List<CellStreamingRequest> m_ActiveStreamingRequests; //Field offset: 0x160
	private ObjectPool<CellStreamingRequest> m_StreamingRequestsPool; //Field offset: 0x168
	private bool m_DiskStreamingUseCompute; //Field offset: 0x170
	private ProbeVolumeScratchBufferPool m_ScratchBufferPool; //Field offset: 0x178
	private OnStreamingCompleteDelegate m_OnStreamingComplete; //Field offset: 0x180
	private OnStreamingCompleteDelegate m_OnBlendingStreamingComplete; //Field offset: 0x188
	private bool m_IsInitialized; //Field offset: 0x190
	private bool m_SupportScenarios; //Field offset: 0x191
	private bool m_SupportScenarioBlending; //Field offset: 0x192
	private bool m_ForceNoDiskStreaming; //Field offset: 0x193
	private bool m_SupportDiskStreaming; //Field offset: 0x194
	private bool m_SupportGPUStreaming; //Field offset: 0x195
	private bool m_UseStreamingAssets; //Field offset: 0x196
	private float m_MinBrickSize; //Field offset: 0x198
	private int m_MaxSubdivision; //Field offset: 0x19C
	private Vector3 m_ProbeOffset; //Field offset: 0x1A0
	private ProbeBrickPool m_Pool; //Field offset: 0x1B0
	private ProbeBrickIndex m_Index; //Field offset: 0x1B8
	private ProbeGlobalIndirection m_CellIndices; //Field offset: 0x1C0
	private ProbeBrickBlendingPool m_BlendingPool; //Field offset: 0x1C8
	private List<BrickChunkAlloc> m_TmpSrcChunks; //Field offset: 0x1D0
	private float[] m_PositionOffsets; //Field offset: 0x1D8
	private Bounds m_CurrGlobalBounds; //Field offset: 0x1E0
	internal Dictionary<int, Cell> cells; //Field offset: 0x1F8
	private ObjectPool<Cell> m_CellPool; //Field offset: 0x200
	private DataLocation m_TemporaryDataLocation; //Field offset: 0x208
	private int m_TemporaryDataLocationMemCost; //Field offset: 0x270
	[Obsolete("This field is only kept for migration purpose. #from(2023.3)")]
	internal ProbeVolumeSceneData sceneData; //Field offset: 0x278
	private Vector3Int minLoadedCellPos; //Field offset: 0x280
	private Vector3Int maxLoadedCellPos; //Field offset: 0x28C
	public Action<ExtraDataActionInput> retrieveExtraDataAction; //Field offset: 0x298
	public Action checksDuringBakeAction; //Field offset: 0x2A0
	private Dictionary<string, ValueTuple<ProbeVolumeBakingSet, List<int>>> m_PendingScenesToBeLoaded; //Field offset: 0x2A8
	private Dictionary<string, List<int>> m_PendingScenesToBeUnloaded; //Field offset: 0x2B0
	private List<string> m_ActiveScenes; //Field offset: 0x2B8
	private ProbeVolumeBakingSetWeakReference m_CurrentBakingSetReference; //Field offset: 0x2C0
	private ProbeVolumeBakingSetWeakReference m_LazyBakingSetReference; //Field offset: 0x2C8
	private bool m_NeedLoadAsset; //Field offset: 0x2D0
	private bool m_ProbeReferenceVolumeInit; //Field offset: 0x2D1
	private bool m_EnabledBySRP; //Field offset: 0x2D2
	private bool m_VertexSampling; //Field offset: 0x2D3
	private bool m_NeedsIndexRebuild; //Field offset: 0x2D4
	private bool m_HasChangedIndex; //Field offset: 0x2D5
	private int m_CBShaderID; //Field offset: 0x2D8
	private ProbeVolumeTextureMemoryBudget m_MemoryBudget; //Field offset: 0x2DC
	private ProbeVolumeBlendingTextureMemoryBudget m_BlendingMemoryBudget; //Field offset: 0x2E0
	private ProbeVolumeSHBands m_SHBands; //Field offset: 0x2E4
	internal bool clearAssetsOnVolumeClear; //Field offset: 0x2E8
	[CompilerGenerated]
	private List<ProbeVolumePerSceneData> <perSceneDataList>k__BackingField; //Field offset: 0x2F0

	public ProbeVolumeBakingSet currentBakingSet
	{
		 get { } //Length: 24
	}

	private Mesh debugMesh
	{
		 get { } //Length: 372
	}

	internal bool diskStreamingEnabled
	{
		 get { } //Length: 32
	}

	internal bool enabledBySRP
	{
		 get { } //Length: 8
	}

	internal Bounds globalBounds
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	internal bool gpuStreamingEnabled
	{
		 get { } //Length: 8
	}

	internal bool hasUnloadedCells
	{
		 get { } //Length: 80
	}

	internal float indexFragmentationRate
	{
		 get { } //Length: 40
	}

	public static ProbeReferenceVolume instance
	{
		 get { } //Length: 88
	}

	public bool isInitialized
	{
		 get { } //Length: 8
	}

	public string lightingScenario
	{
		 get { } //Length: 156
		 set { } //Length: 8
	}

	public bool loadMaxCellsPerFrame
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private ProbeVolumeBakingSet m_CurrentBakingSet
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private ProbeVolumeBakingSet m_LazyBakingSet
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public ProbeVolumeTextureMemoryBudget memoryBudget
	{
		 get { } //Length: 8
	}

	public int numberOfCellsBlendedPerFrame
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private int numberOfCellsLoadedPerFrame
	{
		 get { } //Length: 104
	}

	public string otherScenario
	{
		 get { } //Length: 156
	}

	internal List<ProbeVolumePerSceneData> perSceneDataList
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public bool probeOcclusion
	{
		 get { } //Length: 164
	}

	internal ProbeVolumeDebug probeVolumeDebug
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float scenarioBlendingFactor
	{
		 get { } //Length: 152
		 set { } //Length: 220
	}

	public ProbeVolumeSHBands shBands
	{
		 get { } //Length: 8
	}

	public bool skyOcclusion
	{
		 get { } //Length: 164
	}

	public bool skyOcclusionShadingDirection
	{
		 get { } //Length: 164
	}

	public Color[] subdivisionDebugColors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal bool supportLightingScenarios
	{
		 get { } //Length: 8
	}

	internal bool supportScenarioBlending
	{
		 get { } //Length: 8
	}

	public float turnoverRate
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	private bool useRenderingLayers
	{
		 get { } //Length: 48
	}

	internal bool vertexSampling
	{
		 get { } //Length: 8
	}

	private static ProbeReferenceVolume() { }

	private ProbeReferenceVolume() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_10(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_11() { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_12() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_13(int value) { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_14() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_15(int value) { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_16() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_17(float value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_2() { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_20() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_21(float value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_22() { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_23() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_24(int v) { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_26() { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_27() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_28(int v) { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_3(bool value) { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_30() { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_31() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_32(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_33() { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_34() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_35(float value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_38() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_39(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_4() { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_40() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_41(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_42() { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_43() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_44(float value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_47() { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_48() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_49(float value) { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_5(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_51() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_52(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_53() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_54(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_55() { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_56() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_57(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_58() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_59(bool value) { }

	[CompilerGenerated]
	private float <RegisterDebug>b__43_6() { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_67() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_68(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_69() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_7(float value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_71() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_72(bool value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_73() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_74(bool value) { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_83() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_84(int value) { }

	[CompilerGenerated]
	private int <RegisterDebug>b__43_85() { }

	[CompilerGenerated]
	private void <RegisterDebug>b__43_86(int value) { }

	[CompilerGenerated]
	private bool <RegisterDebug>b__43_9() { }

	[CompilerGenerated]
	private void <RegisterDebug>g__RefreshDebug|43_0(Field<T> field, T value) { }

	[CompilerGenerated]
	private void <RegisterDebug>g__RefreshScenarioNames|43_75(string guid) { }

	private bool AddBlendingBricks(Cell cell) { }

	private bool AddBricks(Cell cell) { }

	private void AddCell(int cellIndex) { }

	internal void AddPendingSceneLoading(string sceneGUID, ProbeVolumeBakingSet bakingSet) { }

	internal void AddPendingSceneRemoval(string sceneGUID) { }

	private void AllocateScratchBufferPoolIfNeeded() { }

	public void BindAPVRuntimeResources(CommandBuffer cmdBuffer, bool isProbeVolumeEnabled) { }

	private static int BlendingComparer(Cell a, Cell b) { }

	public void BlendLightingScenario(string otherScenario, float blendingFactor) { }

	internal float BrickSize(int subdivisionLevel) { }

	private void CancelBlendingStreamingRequest(Cell cell) { }

	private void CancelStreamingRequest(Cell cell) { }

	internal static int CellSize(int subdivisionLevel) { }

	public void Cleanup() { }

	private void CleanupDebug() { }

	private void CleanupLoadedData() { }

	private void CleanupStreaming() { }

	internal void Clear() { }

	private void ClearDebugData() { }

	private void ComputeBestToBeLoadedCells(Vector3 cameraPosition, Vector3 cameraDirection) { }

	private void ComputeBlendingScore(DynamicArray<Cell> cells, float worstScore) { }

	private void ComputeCellGlobalInfo() { }

	private static void ComputeCellStreamingScore(Cell cell, Vector3 cameraPosition, Vector3 cameraDirection) { }

	internal void ComputeEntryMinMax(ref IndirectionEntryInfo entryInfo, ReadOnlySpan<Brick> bricks) { }

	private void ComputeMinMaxStreamingScore() { }

	private void ComputeStreamingScore(Vector3 cameraPosition, Vector3 cameraDirection, DynamicArray<Cell> cells) { }

	private void ComputeStreamingScoreAndWorseLoadedCells(Vector3 cameraPosition, Vector3 cameraDirection) { }

	private CellInstancedDebugProbes CreateInstancedProbes(Cell cell) { }

	public bool DataHasBeenLoaded() { }

	private void DebugCellIndexChanged(Field<T> field, T value) { }

	internal static Vector3 DecodeSkyShadingDirection(uint directionIndex) { }

	private static void DecompressSH(ref SphericalHarmonicsL2 shv) { }

	private static int DefragComparer(Cell a, Cell b) { }

	private void DeinitProbeReferenceVolume() { }

	private void DrawProbeDebug(Camera camera, Texture exposureTexture) { }

	public void EnableMaxCellStreaming(bool value) { }

	private int FindWorstBlendingCellToBeLoaded() { }

	internal void ForceMemoryBudget(ProbeVolumeTextureMemoryBudget budget) { }

	internal void ForceNoDiskStreaming(bool state) { }

	internal void ForceSHBand(ProbeVolumeSHBands shBands) { }

	public ProbeVolumeBakingSet get_currentBakingSet() { }

	private Mesh get_debugMesh() { }

	internal bool get_diskStreamingEnabled() { }

	internal bool get_enabledBySRP() { }

	internal Bounds get_globalBounds() { }

	internal bool get_gpuStreamingEnabled() { }

	internal bool get_hasUnloadedCells() { }

	internal float get_indexFragmentationRate() { }

	public static ProbeReferenceVolume get_instance() { }

	public bool get_isInitialized() { }

	public string get_lightingScenario() { }

	public bool get_loadMaxCellsPerFrame() { }

	private ProbeVolumeBakingSet get_m_CurrentBakingSet() { }

	private ProbeVolumeBakingSet get_m_LazyBakingSet() { }

	public ProbeVolumeTextureMemoryBudget get_memoryBudget() { }

	public int get_numberOfCellsBlendedPerFrame() { }

	private int get_numberOfCellsLoadedPerFrame() { }

	public string get_otherScenario() { }

	[CompilerGenerated]
	internal List<ProbeVolumePerSceneData> get_perSceneDataList() { }

	public bool get_probeOcclusion() { }

	[CompilerGenerated]
	internal ProbeVolumeDebug get_probeVolumeDebug() { }

	public float get_scenarioBlendingFactor() { }

	public ProbeVolumeSHBands get_shBands() { }

	public bool get_skyOcclusion() { }

	public bool get_skyOcclusionShadingDirection() { }

	[CompilerGenerated]
	public Color[] get_subdivisionDebugColors() { }

	internal bool get_supportLightingScenarios() { }

	internal bool get_supportScenarioBlending() { }

	public float get_turnoverRate() { }

	private bool get_useRenderingLayers() { }

	internal bool get_vertexSampling() { }

	private Bounds GetCellBounds(Vector3 cellPosition) { }

	internal float GetDistanceBetweenProbes(int subdivisionLevel) { }

	internal float GetEntrySize() { }

	internal int GetEntrySubdivLevel() { }

	internal bool GetFlattenedProbeData(string scenario, out Vector3[] positions, out SphericalHarmonicsL2[] irradiance, out float[] validity, out Vector4[] occlusion, out Vector4[] skyOcclusion, out Vector3[] skyOcclusionDirections, out Vector3[] virtualOffset) { }

	internal int GetGlobalIndirectionEntryMaxSubdiv() { }

	internal int GetMaxSubdivision(float multiplier) { }

	internal int GetMaxSubdivision() { }

	internal static int GetNumberOfBricksAtSubdiv(IndirectionEntryInfo entryInfo) { }

	public bool GetProbeSamplingDebugResources(Camera camera, out GraphicsBuffer resultBuffer, out Vector2 coords) { }

	public RuntimeResources GetRuntimeResources() { }

	internal static string GetSceneGUID(Scene scene) { }

	private List<BrickChunkAlloc> GetSourceLocations(int count, int chunkSize, DataLocation dataLoc) { }

	public int GetVideoMemoryCost() { }

	private bool HasActiveStreamingRequest(Cell cell) { }

	public void Initialize(in ProbeVolumeSystemParameters parameters) { }

	private void InitializeDebug() { }

	internal void InitializeGlobalIndirection() { }

	private void InitProbeReferenceVolume() { }

	private void InitStreaming() { }

	public bool IsProbeSamplingDebugEnabled() { }

	internal void LoadAllCells() { }

	internal bool LoadCell(Cell cell, bool ignoreErrorLog = null) { }

	private bool LoadCells(List<int> cellIndices) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void LogStreaming(string log) { }

	internal float MaxBrickSize() { }

	internal float MinBrickSize() { }

	internal float MinDistanceBetweenProbes() { }

	private void OnBlendingStreamingComplete(CellStreamingRequest request, CommandBuffer cmd) { }

	private void OnClearLightingdata() { }

	private void OnStreamingComplete(CellStreamingRequest request, CommandBuffer cmd) { }

	private void PerformPendingDeletion() { }

	private void PerformPendingIndexChangeAndInit() { }

	private void PerformPendingLoading() { }

	public void PerformPendingOperations() { }

	internal Vector3 ProbeOffset() { }

	private bool ProcessDiskStreamingRequest(CellStreamingRequest request) { }

	private void ProcessNewRequests() { }

	internal bool ProcessScheduledBakingSet() { }

	private void PushDiskStreamingRequest(Cell cell, string scenario, int poolIndex, OnStreamingCompleteDelegate onStreamingComplete) { }

	internal void RegisterBakingSet(ProbeVolumePerSceneData data) { }

	private void RegisterDebug() { }

	internal void RegisterPerSceneData(ProbeVolumePerSceneData data) { }

	private void ReleaseBricks(Cell cell) { }

	private void ReleasePoolChunks(List<BrickChunkAlloc> chunkList) { }

	private void RemoveCell(int cellIndex) { }

	internal void RemovePendingScene(string sceneGUID, List<int> cellList) { }

	[Obsolete("Use the other override to support sampling offset in debug modes. #from(6000.0)")]
	public void RenderDebug(Camera camera, Texture exposureTexture) { }

	public void RenderDebug(Camera camera, ProbeVolumesOptions options, Texture exposureTexture) { }

	public void RenderFragmentationOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, DebugOverlay debugOverlay) { }

	private bool ReservePoolChunks(int brickCount, List<BrickChunkAlloc> chunkList, bool ignoreErrorLog) { }

	internal void ResetDebugViewToMaxSubdiv() { }

	internal void ScenarioBlendingChanged(bool scenarioChanged) { }

	internal bool ScheduleBakingSet(ProbeVolumeBakingSet bakingSet) { }

	internal void set_globalBounds(Bounds value) { }

	public void set_lightingScenario(string value) { }

	public void set_loadMaxCellsPerFrame(bool value) { }

	private void set_m_CurrentBakingSet(ProbeVolumeBakingSet value) { }

	private void set_m_LazyBakingSet(ProbeVolumeBakingSet value) { }

	public void set_numberOfCellsBlendedPerFrame(int value) { }

	[CompilerGenerated]
	private void set_perSceneDataList(List<ProbeVolumePerSceneData> value) { }

	[CompilerGenerated]
	private void set_probeVolumeDebug(ProbeVolumeDebug value) { }

	public void set_scenarioBlendingFactor(float value) { }

	public void set_turnoverRate(float value) { }

	public void SetActiveBakingSet(ProbeVolumeBakingSet bakingSet) { }

	internal void SetActiveScenario(string scenario, bool verbose = null) { }

	public void SetActiveScene(Scene scene) { }

	private void SetBakingSetAsCurrent(ProbeVolumeBakingSet bakingSet) { }

	public void SetEnableStateFromSRP(bool srpEnablesPV) { }

	internal void SetMaxSubdivision(int maxSubdivision) { }

	public void SetNumberOfCellsLoadedPerFrame(int numberOfCells) { }

	internal void SetSubdivisionDimensions(float minBrickSize, int maxSubdiv, Vector3 offset) { }

	public void SetVertexSamplingEnabled(bool value) { }

	private bool ShouldCullCell(Vector3 cellPosition, Transform cameraTransform, Plane[] frustumPlanes) { }

	private bool ShouldCullCell(Vector3 cellPosition, Vector4[] adjustmentVolumeBounds, int adjustmentVolumeCount) { }

	private void StartIndexDefragmentation() { }

	private bool TryCreateDebugRenderData() { }

	internal bool TryGetPerSceneData(string sceneGUID, out ProbeVolumePerSceneData perSceneData) { }

	private bool TryLoadBlendingCell(Cell cell, DynamicArray<Cell> loadedCells) { }

	private bool TryLoadCell(Cell cell, ref int shBudget, ref int indexBudget, DynamicArray<Cell> loadedCells) { }

	internal void UnloadAllBlendingCells() { }

	internal void UnloadAllCells() { }

	internal void UnloadBakingSet() { }

	internal void UnloadBlendingCell(Cell cell) { }

	private void UnloadBlendingCell(Cell cell, DynamicArray<Cell> unloadedCells) { }

	internal void UnloadCell(Cell cell) { }

	private void UnregisterDebug(bool destroyPanel) { }

	internal void UnregisterPerSceneData(ProbeVolumePerSceneData data) { }

	private void UpdateActiveRequests(CommandBuffer cmd) { }

	private void UpdateBlendingCellStreaming(CommandBuffer cmd) { }

	private void UpdateCellIndex(Cell cell) { }

	public void UpdateCellStreaming(CommandBuffer cmd, Camera camera) { }

	public void UpdateCellStreaming(CommandBuffer cmd, Camera camera, ProbeVolumesOptions options) { }

	internal void UpdateConstantBuffer(CommandBuffer cmd, ProbeVolumeShadingParameters parameters) { }

	private void UpdateDataLocationTexture(Texture output, NativeArray<T> input) { }

	private static void UpdateDebugFromSelection(ref Vector4[] _AdjustmentVolumeBounds, ref int _AdjustmentVolumeCount) { }

	private void UpdateDiskStreaming(CommandBuffer cmd) { }

	private void UpdateIndexDefragmentation() { }

	private void UpdatePool(CommandBuffer cmd, List<BrickChunkAlloc> chunkList, CellStreamingScratchBuffer dataBuffer, CellStreamingScratchBufferLayout layout, int poolIndex) { }

	private void UpdatePool(List<BrickChunkAlloc> chunkList, PerScenarioData data, NativeArray<byte> validityNeighMaskData, NativeArray<ushort> skyOcclusionL0L1Data, NativeArray<byte> skyShadingDirectionIndices, int chunkIndex, int poolIndex) { }

	private void UpdatePoolAndIndex(Cell cell, CellStreamingScratchBuffer dataBuffer, CellStreamingScratchBufferLayout layout, int poolIndex, CommandBuffer cmd) { }

	public bool UpdateShaderVariablesProbeVolumes(CommandBuffer cmd, ProbeVolumesOptions probeVolumeOptions, int taaFrameIndex, bool supportRenderingLayers = null) { }

	private void UpdateSharedData(List<BrickChunkAlloc> chunkList, NativeArray<byte> validityNeighMaskData, NativeArray<ushort> skyOcclusionData, NativeArray<byte> skyShadingDirectionIndices, int chunkIndex) { }

	private void UpdateValidityTextureWithoutMask(Texture output, NativeArray<byte> input) { }

}

