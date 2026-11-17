namespace UnityEngine.UIElements.UIR;

internal class UIRenderDevice : T
{
	private struct DeviceToFree
	{
		public uint handle; //Field offset: 0x0
		public CommandListManager commandListManager; //Field offset: 0x8
		public MeshManager meshManager; //Field offset: 0x10

		public void Dispose() { }

	}

	[Flags]
	private enum EvaluationFlags : int
	{
		None = null,
		MustApplyMaterial = null,
		MustApplyBatchProps = null,
		MustApplyStencil = null,
		ForceRenderTypeBitOffset = null,
		ForceRenderTypeSolid = null,
		ForceRenderTypeTextured = null,
		ForceRenderTypeText = null,
		ForceRenderTypeSvgGradient = null,
		ForceRenderTypeBits = null,
		TextureSlotCountBitOffset = null,
		TextureSlotCount1 = null,
		TextureSlotCount2 = null,
		TextureSlotCount4 = null,
		TextureSlotCount8 = null,
		TextureSlotCountBits = null,
		IsSerializing = null,
		IsRenderingNestedTreeRT = null,
	}

	private struct EvaluationState
	{
		public CommandList activeCommandList; //Field offset: 0x0
		public MaterialPropertyBlock constantProps; //Field offset: 0x8
		public MaterialPropertyBlock batchProps; //Field offset: 0x10
		public MaterialPropertyBlock userProps; //Field offset: 0x18
		public Material material; //Field offset: 0x20
		public int stencilRef; //Field offset: 0x28
		public Page curPage; //Field offset: 0x30
		public EvaluationFlags flags; //Field offset: 0x38
		public VisualElement commandListOwner; //Field offset: 0x40

	}

	public struct Range
	{
		public uint start; //Field offset: 0x0
		public uint count; //Field offset: 0x0

	}

	private static LinkedList<DeviceToFree> m_DeviceFreeQueue; //Field offset: 0x0
	private static int m_ActiveDeviceCount; //Field offset: 0x8
	private static bool m_SubscribedToNotifications; //Field offset: 0xC
	private static bool m_SynchronousFree; //Field offset: 0xD
	private static readonly int s_GradientSettingsTexID; //Field offset: 0x10
	private static readonly int s_ShaderInfoTexID; //Field offset: 0x14
	private static ProfilerMarker s_MarkerFree; //Field offset: 0x18
	private static ProfilerMarker s_MarkerAdvanceFrame; //Field offset: 0x20
	private static ProfilerMarker s_MarkerFence; //Field offset: 0x28
	private static ProfilerMarker s_MarkerBeforeDraw; //Field offset: 0x30
	private static readonly int[] s_EvaluationFlagsToTextureSlotCount; //Field offset: 0x38
	private static readonly int[] s_TextureSlotCountToEvaluationFlags; //Field offset: 0x40
	private nint m_DefaultStencilState; //Field offset: 0x10
	private nint m_VertexDecl; //Field offset: 0x18
	private List<MeshHandle> m_MeshesPendingFree; //Field offset: 0x20
	private CommandListManager m_CommandListManager; //Field offset: 0x28
	private uint[] m_Fences; //Field offset: 0x30
	private MaterialPropertyBlock m_ConstantProps; //Field offset: 0x38
	private MaterialPropertyBlock m_BatchProps; //Field offset: 0x40
	private uint m_FrameIndex; //Field offset: 0x48
	private MeshManager m_MeshManager; //Field offset: 0x50
	private DrawStatistics m_DrawStats; //Field offset: 0x58
	private bool m_RenderingInProgress; //Field offset: 0x84
	private readonly DrawParams m_DrawParams; //Field offset: 0x88
	private readonly TextureSlotManager m_TextureSlotManager; //Field offset: 0x90
	private HashSet<Material> m_ScreenSpaceAlteredMaterials; //Field offset: 0x98
	[CompilerGenerated]
	private bool <breakBatches>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly bool <isFlat>k__BackingField; //Field offset: 0xA1
	[CompilerGenerated]
	private readonly bool <forceGammaRendering>k__BackingField; //Field offset: 0xA2
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0xA3

	public bool breakBatches
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool forceGammaRendering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool isFlat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal static uint maxVerticesPerPage
	{
		 get { } //Length: 8
	}

	private static UIRenderDevice() { }

	public UIRenderDevice(uint initialVertexCapacity = null, uint initialIndexCapacity = null, bool isFlat = null, bool forceGammaRendering = null) { }

	public void AdvanceFrame() { }

	public MeshHandle Allocate(uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

	private void ApplyBatchState(ref EvaluationState st) { }

	private void ApplyDrawCommandState(RenderChainCommand cmd, int textureSlot, Material newMat, bool newMatDiffers, MaterialPropertyBlock userProps, EvaluationFlags defaultTextureSlotCountFlags, bool kickRanges, Texture gradientSettings, Texture shaderInfo, ref EvaluationState st) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	private void DrawRanges(GPUBuffer<ushort> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges, CommandList commandList) { }

	public void EvaluateChain(RenderChainCommand head, Material defaultMat, Texture gradientSettings, Texture shaderInfo, Nullable<Rect> scissor, Vector2 boundsMin, float pixelsPerPoint, bool isSerializing, TextureSlotCount defaultTextureSlotCount, bool isRenderingNestedTreeRT, ref Exception immediateException) { }

	private static int FlagsToTextureSlotCount(EvaluationFlags flags) { }

	internal static void FlushAllPendingDeviceDisposes() { }

	public void Free(MeshHandle mesh) { }

	[CompilerGenerated]
	public bool get_breakBatches() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	public bool get_forceGammaRendering() { }

	[CompilerGenerated]
	public bool get_isFlat() { }

	internal static uint get_maxVerticesPerPage() { }

	private void InitializeConstantProperties(MaterialPropertyBlock constantProps, Texture gradientSettings, Texture shaderInfo) { }

	private void InitVertexDeclaration() { }

	private bool IsComponentDisabledForCommandListOwner(VisualElement owner) { }

	private void KickRanges(DrawBufferRange* ranges, ref int rangesReady, ref int rangesStart, int rangesCount, Page curPage, CommandList commandList) { }

	private static void OnEngineUpdateGlobal() { }

	private static void OnFlushPendingResources() { }

	public void OnFrameRenderingBegin() { }

	internal static void PrepareForGfxDeviceRecreate() { }

	public static void ProcessDeviceFreeQueue() { }

	internal static NativeSlice<T> PtrToSlice(void* p, int count) { }

	private void ResetScreenSpaceMaterials() { }

	[CompilerGenerated]
	public void set_breakBatches(bool value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	private void SetupCommandList(ref EvaluationState st, Texture gradientSettings, Texture shaderInfo, CommandFlags commandFlags) { }

	private static EvaluationFlags TextureSlotCountToFlags(TextureSlotCount count) { }

	public void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

	public void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex> vertexData) { }

	private void UpdateFenceValue() { }

	private void WaitOnCpuFence(uint fence) { }

	internal static void WrapUpGfxDeviceRecreate() { }

}

