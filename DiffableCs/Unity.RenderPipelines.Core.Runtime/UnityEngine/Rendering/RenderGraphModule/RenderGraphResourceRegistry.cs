namespace UnityEngine.Rendering.RenderGraphModule;

internal class RenderGraphResourceRegistry
{
	public struct RandomWriteResourceInfo
	{
		public ResourceHandle h; //Field offset: 0x0
		public bool preserveCounterValue; //Field offset: 0xC

	}

	private delegate ResourceCallback
	{

		public ResourceCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(InternalRenderGraphContext rgContext, IRenderGraphResource res, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	}

	private delegate ResourceCreateCallback
	{

		public ResourceCreateCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(InternalRenderGraphContext rgContext, IRenderGraphResource res, AsyncCallback callback, object object) { }

		public virtual bool EndInvoke(IAsyncResult result) { }

		public virtual bool Invoke(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	}

	private const int kSharedResourceLifetime = null; //Field offset: 0x0
	private static RenderGraphResourceRegistry m_CurrentRegistry; //Field offset: 0x0
	private const int kInitialRendererListCount = null; //Field offset: 0x0
	private static RenderTargetIdentifier emptyId; //Field offset: 0x8
	private static RenderTargetIdentifier builtinCameraRenderTarget; //Field offset: 0x30
	private RenderGraphResourcesData[] m_RenderGraphResources; //Field offset: 0x10
	private DynamicArray<RendererListResource> m_RendererListResources; //Field offset: 0x18
	private DynamicArray<RendererListLegacyResource> m_RendererListLegacyResources; //Field offset: 0x20
	private RenderGraphDebugParams m_RenderGraphDebug; //Field offset: 0x28
	private int m_CurrentFrameIndex; //Field offset: 0x30
	private int m_ExecutionCount; //Field offset: 0x34
	private RTHandle m_CurrentBackbuffer; //Field offset: 0x38
	private List<RendererList> m_ActiveRendererLists; //Field offset: 0x40
	internal bool forceManualClearOfResource; //Field offset: 0x48

	internal static RenderGraphResourceRegistry current
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	private static RenderGraphResourceRegistry() { }

	internal RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug) { }

	private RenderGraphResourceRegistry() { }

	internal void BeginExecute(int currentFrameIndex) { }

	internal void BeginRenderGraph(int executionCount) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckBufferResource(BufferResource bufferResource) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckHandleValidity(in ResourceHandle res) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckHandleValidity(RenderGraphResourceType type, int index) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckTextureResource(TextureResource texResource) { }

	internal void Cleanup() { }

	internal void Clear(bool onException) { }

	internal bool ClearResource(InternalRenderGraphContext rgContext, int type, int index) { }

	private void ClearTexture(InternalRenderGraphContext rgContext, TextureResource resource) { }

	internal BufferHandle CreateBuffer(in BufferDesc desc, int transientPassIndex = null) { }

	internal RendererListHandle CreateGizmoRendererList(ScriptableRenderContext context, in Camera camera, in GizmoSubset gizmoSubset) { }

	internal bool CreatePooledResource(InternalRenderGraphContext rgContext, in ResourceHandle handle) { }

	internal bool CreatePooledResource(InternalRenderGraphContext rgContext, int type, int index) { }

	internal RendererListHandle CreateRendererList(in RendererListDesc desc) { }

	internal RendererListHandle CreateRendererList(in RendererListParams desc) { }

	internal void CreateRendererLists(List<RendererListHandle> rendererLists, ScriptableRenderContext context) { }

	internal RendererListHandle CreateShadowRendererList(ScriptableRenderContext context, ref ShadowDrawingSettings shadowDrawinSettings) { }

	internal TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease) { }

	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera) { }

	internal TextureHandle CreateTexture(in TextureDesc desc, int transientPassIndex = null) { }

	private bool CreateTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	internal RendererListHandle CreateUIOverlayRendererList(ScriptableRenderContext context, in Camera camera, in UISubset uiSubset) { }

	internal RendererListHandle CreateWireOverlayRendererList(ScriptableRenderContext context, in Camera camera) { }

	internal void EnableIntraFrameMemoryAliasing(bool enabled) { }

	internal void EndExecute() { }

	internal static RenderGraphResourceRegistry get_current() { }

	internal GraphicsBuffer GetBuffer(int index) { }

	internal GraphicsBuffer GetBuffer(in BufferHandle handle) { }

	private BufferResource GetBufferResource(in ResourceHandle handle) { }

	private BufferResource GetBufferResource(int index) { }

	internal int GetBufferResourceCount() { }

	internal BufferDesc GetBufferResourceDesc(in ResourceHandle handle, bool noThrowOnInvalidDesc = null) { }

	internal GraphicsFormat GetFormat(GraphicsFormat color, GraphicsFormat depthStencil) { }

	internal ResourceHandle GetLatestVersionHandle(in ResourceHandle res) { }

	internal string GetName(in TextureHandle handle) { }

	internal RayTracingAccelerationStructure GetRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle handle) { }

	private RayTracingAccelerationStructureResource GetRayTracingAccelerationStructureResource(in ResourceHandle handle) { }

	internal int GetRayTracingAccelerationStructureResourceCount() { }

	internal RendererList GetRendererList(in RendererListHandle handle) { }

	internal string GetRenderGraphResourceName(in ResourceHandle res) { }

	internal string GetRenderGraphResourceName(RenderGraphResourceType type, int index) { }

	internal int GetRenderGraphResourceTransientIndex(in ResourceHandle res) { }

	internal void GetRenderTargetInfo(in ResourceHandle res, out RenderTargetInfo outInfo) { }

	internal int GetResourceCount(RenderGraphResourceType type) { }

	internal IRenderGraphResource GetResourceLowLevel(in ResourceHandle res) { }

	internal int GetSharedResourceCount(RenderGraphResourceType type) { }

	internal RTHandle GetTexture(in TextureHandle handle) { }

	internal RTHandle GetTexture(int index) { }

	internal TextureResource GetTextureResource(int index) { }

	internal TextureResource GetTextureResource(in ResourceHandle handle) { }

	internal int GetTextureResourceCount() { }

	internal TextureDesc GetTextureResourceDesc(in ResourceHandle handle, bool noThrowOnInvalidDesc = null) { }

	internal ResourceHandle GetZeroVersionHandle(in ResourceHandle res) { }

	internal TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, in RenderTargetInfo info, in ImportResourceParams importParams) { }

	internal BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer) { }

	internal RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure(in RayTracingAccelerationStructure accelStruct, string name) { }

	internal TextureHandle ImportTexture(in RTHandle rt, bool isBuiltin = null) { }

	internal TextureHandle ImportTexture(in RTHandle rt, in ImportResourceParams importParams, bool isBuiltin = null) { }

	internal TextureHandle ImportTexture(in RTHandle rt, RenderTargetInfo info, in ImportResourceParams importParams) { }

	internal void IncrementReadCount(in ResourceHandle res) { }

	internal ResourceHandle IncrementWriteCount(in ResourceHandle res) { }

	internal bool IsGraphicsResourceCreated(in ResourceHandle res) { }

	internal bool IsRendererListCreated(in RendererListHandle res) { }

	internal bool IsRenderGraphResourceBackBuffer(in ResourceHandle res) { }

	internal bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index) { }

	internal bool IsRenderGraphResourceImported(in ResourceHandle res) { }

	internal bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index) { }

	internal bool IsRenderGraphResourceShared(in ResourceHandle res) { }

	private void ManageSharedRenderGraphResources() { }

	internal void PurgeUnusedGraphicsResources() { }

	internal void RefreshSharedTextureDesc(in TextureHandle texture, in TextureDesc desc) { }

	internal void ReleasePooledResource(InternalRenderGraphContext rgContext, in ResourceHandle handle) { }

	internal void ReleasePooledResource(InternalRenderGraphContext rgContext, int type, int index) { }

	internal void ReleaseSharedTexture(in TextureHandle texture) { }

	private void ReleaseTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	internal static void set_current(RenderGraphResourceRegistry value) { }

	internal void SetTextureAsMemoryLess(in ResourceHandle handle) { }

	internal bool TextureNeedsFallback(in TextureHandle handle) { }

	internal void UpdateSharedResourceLastFrameIndex(in ResourceHandle handle) { }

	internal void UpdateSharedResourceLastFrameIndex(int type, int index) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateBufferDesc(in BufferDesc desc) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	internal void ValidateFormat(GraphicsFormat color, GraphicsFormat depthStencil) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateRendererListDesc(in RendererListDesc desc) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateRenderTarget(in ResourceHandle res) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateTextureDesc(in TextureDesc desc) { }

}

