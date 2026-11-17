namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public class RenderGraph
{
	internal class DebugData
	{
		public class BufferResourceData
		{
			public int count; //Field offset: 0x10
			public int stride; //Field offset: 0x14
			public Target target; //Field offset: 0x18
			public UsageFlags usage; //Field offset: 0x1C

			public BufferResourceData() { }

		}

		public class NRPInfo
		{
			public struct PassCompatibilityInfo
			{
				public string message; //Field offset: 0x0
				public bool isCompatible; //Field offset: 0x8

			}

			[SerializeReference]
			public NativeRenderPassInfo nativePassInfo; //Field offset: 0x10
			public List<int> textureFBFetchList; //Field offset: 0x18
			public List<int> setGlobals; //Field offset: 0x20
			public int width; //Field offset: 0x28
			public int height; //Field offset: 0x2C
			public int volumeDepth; //Field offset: 0x30
			public int samples; //Field offset: 0x34
			public bool hasDepth; //Field offset: 0x38

			public NRPInfo() { }

		}

		[DebuggerDisplay("PassDebug: {name}")]
		public struct PassData
		{
			public class NativeRenderPassInfo
			{
				public class AnalyticsPayload : IPayload
				{
					public GraphicsDeviceType graphicsDeviceType; //Field offset: 0x14
					public DeviceType deviceType; //Field offset: 0x18
					public string deviceModel; //Field offset: 0x20
					public string gpuVendor; //Field offset: 0x28
					public string gpuName; //Field offset: 0x30

					public AnalyticsPayload() { }

				}

				public class AttachmentInfo
				{
					public string resourceName; //Field offset: 0x10
					public string loadReason; //Field offset: 0x18
					public string storeReason; //Field offset: 0x20
					public string storeMsaaReason; //Field offset: 0x28
					public int attachmentIndex; //Field offset: 0x30
					public SerializableNativePassAttachment attachment; //Field offset: 0x38

					public AttachmentInfo() { }

				}

				public string passBreakReasoning; //Field offset: 0x10
				public List<AttachmentInfo> attachmentInfos; //Field offset: 0x18
				public SerializedDictionary<int, PassCompatibilityInfo> passCompatibility; //Field offset: 0x20
				public List<int> mergedPassIds; //Field offset: 0x28

				public NativeRenderPassInfo() { }

			}

			public class ResourceIdLists
			{

				public ResourceIdLists() { }

			}

			public string name; //Field offset: 0x0
			public RenderGraphPassType type; //Field offset: 0x8
			public ResourceIdLists resourceReadLists; //Field offset: 0x10
			public ResourceIdLists resourceWriteLists; //Field offset: 0x18
			public bool culled; //Field offset: 0x20
			public bool async; //Field offset: 0x21
			public int nativeSubPassIndex; //Field offset: 0x24
			public int syncToPassIndex; //Field offset: 0x28
			public int syncFromPassIndex; //Field offset: 0x2C
			public bool generateDebugData; //Field offset: 0x30
			[SerializeReference]
			public NRPInfo nrpInfo; //Field offset: 0x38
			public PassScriptInfo scriptInfo; //Field offset: 0x40

		}

		[DebuggerDisplay("ResourceDebug: {name} [{creationPassIndex}:{releasePassIndex}]")]
		public struct ResourceData
		{
			public string name; //Field offset: 0x0
			public bool imported; //Field offset: 0x8
			public int creationPassIndex; //Field offset: 0xC
			public int releasePassIndex; //Field offset: 0x10
			public List<int> consumerList; //Field offset: 0x18
			public List<int> producerList; //Field offset: 0x20
			public bool memoryless; //Field offset: 0x28
			[SerializeReference]
			public TextureResourceData textureData; //Field offset: 0x30
			[SerializeReference]
			public BufferResourceData bufferData; //Field offset: 0x38

		}

		public class ResourceDataLists
		{

			public ResourceDataLists() { }

		}

		[DefaultMember("Item")]
		public class ResourceLists`1
		{
			[SerializeField]
			private List<T> m_Textures; //Field offset: 0x0
			[SerializeField]
			private List<T> m_Buffers; //Field offset: 0x0
			[SerializeField]
			private List<T> m_AccelerationStructures; //Field offset: 0x0

			public List<T> Item
			{
				 get { } //Length: 120
				 set { } //Length: 276
			}

			public ResourceLists`1() { }

			public void Clear() { }

			public List<T> get_Item(int index) { }

			public void set_Item(int index, List<T> value) { }

		}

		public class SerializableNativePassAttachment
		{
			public RenderBufferLoadAction loadAction; //Field offset: 0x10
			public RenderBufferStoreAction storeAction; //Field offset: 0x14
			public bool memoryless; //Field offset: 0x18
			public int mipLevel; //Field offset: 0x1C
			public int depthSlice; //Field offset: 0x20

			public SerializableNativePassAttachment(NativePassAttachment att) { }

		}

		public class TextureResourceData
		{
			public int width; //Field offset: 0x10
			public int height; //Field offset: 0x14
			public int depth; //Field offset: 0x18
			public bool bindMS; //Field offset: 0x1C
			public int samples; //Field offset: 0x20
			public GraphicsFormat format; //Field offset: 0x24
			public bool clearBuffer; //Field offset: 0x28

			public TextureResourceData() { }

		}

		public string executionName; //Field offset: 0x10
		public bool valid; //Field offset: 0x18
		public string captureSourceString; //Field offset: 0x20
		public string captureTimestamp; //Field offset: 0x28
		public int graphHash; //Field offset: 0x30
		public List<PassData> passList; //Field offset: 0x38
		public ResourceDataLists resourceLists; //Field offset: 0x40

		public DebugData(string executionName) { }

		public void Clear() { }

	}

	internal static class DebugDataSerialization
	{

		public static DebugData FromJson(string json) { }

		public static string ToJson(DebugData debugData) { }

	}

	internal class DebugExecutionItem
	{
		[CompilerGenerated]
		private readonly EntityId <id>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <name>k__BackingField; //Field offset: 0x18

		public EntityId id
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public DebugExecutionItem(EntityId id, string name) { }

		[CompilerGenerated]
		public EntityId get_id() { }

		[CompilerGenerated]
		public string get_name() { }

	}

	internal delegate OnExecutionRegisteredDelegate
	{

		public OnExecutionRegisteredDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string graphName, EntityId executionId, string executionName, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string graphName, EntityId executionId, string executionName) { }

	}

	internal delegate OnGraphRegisteredDelegate
	{

		public OnGraphRegisteredDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string graphName, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string graphName) { }

	}

	public struct PassScriptInfo
	{
		public string filePath; //Field offset: 0x0
		public int line; //Field offset: 0x8

	}

	private class ProfilingScopePassData
	{
		public ProfilingSampler sampler; //Field offset: 0x10

		public ProfilingScopePassData() { }

	}

	internal static class RenderGraphExceptionMessages
	{
		internal static bool enableCaller; //Field offset: 0x0
		internal const string k_MoreThanOneResourceForMRTIndex = null; //Field offset: 0x0
		internal const string k_MoreThanOneTextureForFragInputIndex = null; //Field offset: 0x0
		internal const string k_MoreThanOneTextureRandomWriteInputIndex = null; //Field offset: 0x0
		internal const string k_MultipleDepthTextures = null; //Field offset: 0x0
		internal const string k_LoadingMemorylessResource = null; //Field offset: 0x0
		internal const string k_ResolvignMemorylessResource = null; //Field offset: 0x0
		internal const string k_RenderPassIsEmpty = null; //Field offset: 0x0
		internal const string k_RenderPassHasInvalidProperties = null; //Field offset: 0x0
		internal const string k_ShadingRateImageAttachmentDoesNotMatch = null; //Field offset: 0x0
		internal const string k_AttachmentsDoNotMatch = null; //Field offset: 0x0
		internal const string k_MultisampledShaderResolveInvalidAttachmentSetup = null; //Field offset: 0x0
		internal const string k_MultisampledShaderResolveInputAttachmentNotMemoryless = null; //Field offset: 0x0
		internal const string k_InvalidMRTSetup = null; //Field offset: 0x0
		internal const string k_NoDepthBufferMRT = null; //Field offset: 0x0
		internal const string k_InvalidDepthAndColorTargets = null; //Field offset: 0x0
		internal const string k_InvalidResourceType = null; //Field offset: 0x0
		internal const string k_NoRenderFunction = null; //Field offset: 0x0
		internal const string k_ReadWriteTransient = null; //Field offset: 0x0
		internal const string k_BeginNoActivePass = null; //Field offset: 0x0
		internal const string k_InvalidResource = null; //Field offset: 0x0
		internal const string k_SetRenderAttachmentOnDepthTexture = null; //Field offset: 0x0
		internal const string k_RenderGraphExecutionError = null; //Field offset: 0x0
		private const string k_ErrorDefaultMessage = null; //Field offset: 0x0
		internal const string k_NonTextureAsAttachmentError = null; //Field offset: 0x0
		internal const string k_OneResourceTwoVersionsError = null; //Field offset: 0x0
		internal const string k_UseTextureRandWriteTwoVersionsError = null; //Field offset: 0x0
		internal const string k_InvalidGetRenderTargetInfoResultsError = null; //Field offset: 0x0
		internal const string k_CannotDetermineSubPassFlagNoDepth = null; //Field offset: 0x0
		internal const string k_SetRenderAttachmentOnGlobalTexture = null; //Field offset: 0x0
		internal const string k_AddingOlderAttachmentVersion = null; //Field offset: 0x0
		internal const string k_NonIncrementalCreationCall = null; //Field offset: 0x0
		internal const string k_NonIncrementalDestructionCall = null; //Field offset: 0x0
		internal const string k_UndisposedBuilderPreviousPass = null; //Field offset: 0x0
		internal const string k_WriteToVersionedResource = null; //Field offset: 0x0
		internal const string k_WriteToResourceTwice = null; //Field offset: 0x0
		internal const string k_TextureAlreadyBeingUsedThroughSetAttachment = null; //Field offset: 0x0
		internal const string k_SetRenderAttachmentTextureAlreadyUsed = null; //Field offset: 0x0
		internal const string k_GraphPassesCalledBeforeCompactedNonCulledRasterPasses = null; //Field offset: 0x0
		internal const string k_NoActivePassForSubpass = null; //Field offset: 0x0
		private static readonly Dictionary<RenderGraphState, string> m_RenderGraphStateMessages; //Field offset: 0x8

		private static RenderGraphExceptionMessages() { }

		internal static string GetExceptionMessage(RenderGraphState state) { }

		private static string GetHigherCaller() { }

		internal static string IncompatibleTextureUVOrigin(TextureUVOriginSelection origin, string attachmentType, string attachmentName, RenderGraphResourceType attachmentResourceType, int attachmentResourceIndex, TextureUVOriginSelection attachmentOrigin) { }

		internal static string IncompatibleTextureUVOriginStore(string firstAttachmentName, TextureUVOriginSelection firstAttachmentOrigin, string secondAttachmentName, TextureUVOriginSelection secondAttachmentOrigin) { }

		internal static string IncompatibleTextureUVOriginUseTexture(TextureUVOriginSelection origin) { }

		internal static string MismatchInDimensions(string name, int fragWidth, int fragHeight, int fragVolumeDepth, ResourceUnversionedData resInfo) { }

		internal static string MismatchInMSAASamlpes(string name, int expectedSamples, int actualSamples) { }

		internal static string NoGlobalTextureAtPropertyID(int propertyId) { }

		internal static string UseDepthWithColorFormat(GraphicsFormat colorFormat) { }

		internal static string UseTransientTextureInWrongPass(int transientIndex) { }

	}

	public static readonly int kMaxMRTCount; //Field offset: 0x0
	private const string k_BeginProfilingSamplerPassName = null; //Field offset: 0x0
	private const string k_EndProfilingSamplerPassName = null; //Field offset: 0x0
	internal static Nullable<bool> s_EnableCompilationCachingForTests; //Field offset: 0x4
	private static Dictionary<RenderGraph, List<DebugExecutionItem>> s_RegisteredExecutions; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <enableValidityChecks>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static OnGraphRegisteredDelegate onGraphRegistered; //Field offset: 0x18
	[CompilerGenerated]
	private static OnGraphRegisteredDelegate onGraphUnregistered; //Field offset: 0x20
	[CompilerGenerated]
	private static OnExecutionRegisteredDelegate onExecutionRegistered; //Field offset: 0x28
	private static bool s_DebugSessionWasActive; //Field offset: 0x30
	private NativePassCompiler nativeCompiler; //Field offset: 0x10
	[CompilerGenerated]
	private bool <nativeRenderPassesEnabled>k__BackingField; //Field offset: 0x18
	internal RenderGraphResourceRegistry m_Resources; //Field offset: 0x20
	internal RenderGraphObjectPool m_RenderGraphPool; //Field offset: 0x28
	private RenderGraphBuilders m_builderInstance; //Field offset: 0x30
	private RenderGraphValidationLayer m_ValidationLayer; //Field offset: 0x38
	internal List<RenderGraphPass> m_RenderPasses; //Field offset: 0x40
	private List<RendererListHandle> m_RendererLists; //Field offset: 0x48
	private RenderGraphDebugParams m_DebugParameters; //Field offset: 0x50
	private RenderGraphDefaultResources m_DefaultResources; //Field offset: 0x58
	private Dictionary<int, ProfilingSampler> m_DefaultProfilingSamplers; //Field offset: 0x60
	private InternalRenderGraphContext m_RenderGraphContext; //Field offset: 0x68
	private CommandBuffer m_PreviousCommandBuffer; //Field offset: 0x70
	private RenderGraphCompilationCache m_CompilationCache; //Field offset: 0x78
	private EntityId m_CurrentExecutionId; //Field offset: 0x80
	private bool m_CurrentExecutionCanGenerateDebugData; //Field offset: 0x88
	private int m_ExecutionCount; //Field offset: 0x8C
	private int m_CurrentFrameIndex; //Field offset: 0x90
	private bool m_ExecutionExceptionWasRaised; //Field offset: 0x94
	private bool m_EnableCompilationCaching; //Field offset: 0x95
	private RenderGraphState m_RenderGraphState; //Field offset: 0x98
	private RenderTextureUVOriginStrategy m_renderTextureUVOriginStrategy; //Field offset: 0x9C
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0xA0
	private Dictionary<int, TextureHandle> registeredGlobals; //Field offset: 0xA8

	internal static event OnExecutionRegisteredDelegate onExecutionRegistered
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	internal static event OnGraphRegisteredDelegate onGraphRegistered
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	internal static event OnGraphRegisteredDelegate onGraphUnregistered
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	internal bool areAnySettingsActive
	{
		 get { } //Length: 64
	}

	internal RenderGraphDebugParams debugParams
	{
		 get { } //Length: 8
	}

	public RenderGraphDefaultResources defaultResources
	{
		 get { } //Length: 8
	}

	internal static bool enableValidityChecks
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool isRenderGraphViewerActive
	{
		 get { } //Length: 76
	}

	public string name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Obsolete("RenderGraph always enables native render pass support. #from(6000.5)")]
	public bool nativeRenderPassesEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal RenderGraphState RenderGraphState
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderTextureUVOriginStrategy renderTextureUVOriginStrategy
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal RenderGraphValidationLayer validationLayer
	{
		 set { } //Length: 4
	}

	private static RenderGraph() { }

	public RenderGraph(string name = null) { }

	[CompilerGenerated]
	internal static void add_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void add_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void add_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, ProfilingSampler sampler, string file = null, int line = null) { }

	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, string file = null, int line = null) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void AddPassDebugMetadata(RenderGraphPass renderPass, string file, int line) { }

	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, string file = null, int line = null) { }

	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = null, int line = null) { }

	[Obsolete("AddRenderPass() is deprecated, use AddRasterRenderPass/AddComputePass/AddUnsafePass() instead.", True)]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = null, int line = null) { }

	[Obsolete("AddRenderPass() is deprecated, use AddRasterRenderPass/AddComputePass/AddUnsafePass() instead.", True)]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, string file = null, int line = null) { }

	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, string file = null, int line = null) { }

	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, ProfilingSampler sampler, string file = null, int line = null) { }

	internal ValueCollection<int, TextureHandle> AllGlobals() { }

	public void BeginProfilingSampler(ProfilingSampler sampler, string file = null, int line = null) { }

	public void BeginRecording(in RenderGraphParameters parameters) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenActive() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenExecuting() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenIdle() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordingGraph() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordingPass() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordPassOrExecute() { }

	public void Cleanup() { }

	internal void CleanupResourcesAndGraph() { }

	private void ClearCacheIfNewActiveDebugSession() { }

	private void ClearCompiledGraph() { }

	internal void ClearCurrentCompiledGraph() { }

	internal void ClearGlobalBindings() { }

	private void ClearRenderPasses() { }

	internal NativePassCompiler CompileNativeRenderGraph(int graphHash) { }

	internal int ComputeGraphHash() { }

	public BufferHandle CreateBuffer(in BufferHandle graphicsBuffer) { }

	public BufferHandle CreateBuffer(in BufferDesc desc) { }

	public RendererListHandle CreateGizmoRendererList(in Camera camera, in GizmoSubset gizmoSubset) { }

	public RendererListHandle CreateRendererList(in RendererListParams desc) { }

	public RendererListHandle CreateRendererList(in RendererListDesc desc) { }

	public RendererListHandle CreateShadowRendererList(ref ShadowDrawingSettings shadowDrawingSettings) { }

	[Obsolete("CreateSharedTexture() and shared texture workflow are deprecated, use ImportTexture() workflow instead.", True)]
	public TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease = null) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	public TextureHandle CreateTexture(in TextureDesc desc) { }

	public TextureHandle CreateTexture(TextureHandle texture) { }

	public TextureHandle CreateTexture(TextureHandle texture, string name, bool clear = null) { }

	public void CreateTextureIfInvalid(in TextureDesc desc, ref TextureHandle texture) { }

	public RendererListHandle CreateUIOverlayRendererList(in Camera camera, in UISubset uiSubset) { }

	public RendererListHandle CreateUIOverlayRendererList(in Camera camera) { }

	public RendererListHandle CreateWireOverlayRendererList(in Camera camera) { }

	public void EndFrame() { }

	public void EndProfilingSampler(ProfilingSampler sampler, string file = null, int line = null) { }

	public void EndRecordingAndExecute() { }

	internal void Execute() { }

	private void ExecuteNativeRenderGraph() { }

	private void GenerateDebugData(int graphHash) { }

	internal bool get_areAnySettingsActive() { }

	internal RenderGraphDebugParams get_debugParams() { }

	public RenderGraphDefaultResources get_defaultResources() { }

	[CompilerGenerated]
	internal static bool get_enableValidityChecks() { }

	public static bool get_isRenderGraphViewerActive() { }

	[CompilerGenerated]
	public string get_name() { }

	[CompilerGenerated]
	public bool get_nativeRenderPassesEnabled() { }

	internal RenderGraphState get_RenderGraphState() { }

	public RenderTextureUVOriginStrategy get_renderTextureUVOriginStrategy() { }

	public BufferDesc GetBufferDesc(in BufferHandle graphicsBuffer) { }

	private ProfilingSampler GetDefaultProfilingSampler(string name) { }

	private static string GetExecutionNameAllocates(EntityId entityId) { }

	internal TextureHandle GetGlobal(int globalPropertyId) { }

	internal bool GetImportedFallback(TextureDesc desc, out TextureHandle fallback) { }

	internal static Dictionary<RenderGraph, List<DebugExecutionItem>> GetRegisteredExecutions() { }

	public static List<RenderGraph> GetRegisteredRenderGraphs() { }

	public RenderTargetInfo GetRenderTargetInfo(TextureHandle texture) { }

	public TextureDesc GetTextureDesc(in TextureHandle texture) { }

	internal string GetTextureName(in TextureHandle textureHandle) { }

	internal List<Widget> GetWidgetList() { }

	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	[Obsolete("This overload is deprecated, use ImportBackbuffer(RenderTargetIdentifier, RenderTargetInfo, ImportResourceParams) instead.", True)]
	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt) { }

	public BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer) { }

	[Obsolete("ImportBuffer with forceRelease parameter is deprecated. Use ImportBuffer without it instead. #from(6000.3)", True)]
	public BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer, bool forceRelease = null) { }

	public RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure(in RayTracingAccelerationStructure accelStruct, string name = null) { }

	public TextureHandle ImportShadingRateImageTexture(RTHandle rt) { }

	public TextureHandle ImportTexture(RTHandle rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	public TextureHandle ImportTexture(RTHandle rt) { }

	public TextureHandle ImportTexture(RTHandle rt, ImportResourceParams importParams) { }

	internal TextureHandle ImportTexture(RTHandle rt, bool isBuiltin) { }

	private void InvalidateContext() { }

	internal bool IsGlobal(int globalPropertyId) { }

	[Obsolete("RefreshSharedTextureDesc() and shared texture workflow are deprecated, use ImportTexture() workflow instead.", True)]
	public void RefreshSharedTextureDesc(TextureHandle handle, in TextureDesc desc) { }

	public void RegisterDebug(Panel panel = null) { }

	private void RegisterGraph() { }

	[Obsolete("ReleaseSharedTexture() and shared texture workflow are deprecated, use ImportTexture() workflow instead.", True)]
	public void ReleaseSharedTexture(TextureHandle texture) { }

	[CompilerGenerated]
	internal static void remove_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void remove_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void remove_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	public bool ResetGraphAndLogException(Exception e) { }

	[CompilerGenerated]
	private static void set_enableValidityChecks(bool value) { }

	[CompilerGenerated]
	private void set_name(string value) { }

	[CompilerGenerated]
	public void set_nativeRenderPassesEnabled(bool value) { }

	internal void set_RenderGraphState(RenderGraphState value) { }

	internal void set_renderTextureUVOriginStrategy(RenderTextureUVOriginStrategy value) { }

	internal void set_validationLayer(RenderGraphValidationLayer value) { }

	internal void SetGlobal(in TextureHandle h, int globalPropertyId) { }

	internal void SetIntraFrameMemoryAliasing(bool enabled) { }

	public void UnRegisterDebug() { }

	private void UnregisterGraph() { }

}

