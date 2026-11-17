namespace UnityEngine.Rendering;

[NativeHeader("Modules/UI/Canvas.h")]
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableDrawRenderersUtility.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableRenderContext.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderContext.bindings.h")]
public struct ScriptableRenderContext : AlignOfHelper<UnsafeList<PassRandomWriteData>>
{
	public class StandardRequest
	{
		public RenderTexture destination; //Field offset: 0x10
		public int mipLevel; //Field offset: 0x18
		public CubemapFace face; //Field offset: 0x1C
		public int slice; //Field offset: 0x20

		public StandardRequest() { }

	}

	private static readonly ShaderTagId kRenderTypeTag; //Field offset: 0x0
	private nint m_Ptr; //Field offset: 0x0

	private static ScriptableRenderContext() { }

	internal ScriptableRenderContext(nint ptr) { }

	public RendererList CreateGizmoRendererList(Camera camera, GizmoSubset gizmoSubset) { }

	private RendererList CreateGizmoRendererList_Internal(Camera camera, GizmoSubset gizmoSubset) { }

	private static void CreateGizmoRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint camera, GizmoSubset gizmoSubset, out RendererList ret) { }

	public RendererList CreateRendererList(ref RendererListParams param) { }

	private RendererList CreateRendererList_Internal(nint cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, nint tagValues, nint stateBlocks, int stateCount) { }

	private static void CreateRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, in ShaderTagId tagName, bool isPassTagName, nint tagValues, nint stateBlocks, int stateCount, out RendererList ret) { }

	public RendererList CreateShadowRendererList(ref ShadowDrawingSettings settings) { }

	private RendererList CreateShadowRendererList_Internal(nint shadowDrawinSettings) { }

	private static void CreateShadowRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint shadowDrawinSettings, out RendererList ret) { }

	public RendererList CreateSkyboxRendererList(Camera camera) { }

	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	private RendererList CreateSkyboxRendererList_Internal(Camera camera, int mode, Matrix4x4 proj, Matrix4x4 view, Matrix4x4 projR, Matrix4x4 viewR) { }

	private static void CreateSkyboxRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint camera, int mode, in Matrix4x4 proj, in Matrix4x4 view, in Matrix4x4 projR, in Matrix4x4 viewR, out RendererList ret) { }

	public RendererList CreateUIOverlayRendererList(Camera camera, UISubset uiSubset) { }

	private RendererList CreateUIOverlayRendererList_Internal(Camera camera, UISubset uiSubset) { }

	private static void CreateUIOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint camera, UISubset uiSubset, out RendererList ret) { }

	public RendererList CreateWireOverlayRendererList(Camera camera) { }

	private RendererList CreateWireOverlayRendererList_Internal(Camera camera) { }

	private static void CreateWireOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, nint camera, out RendererList ret) { }

	public CullingResults Cull(ref ScriptableCullingParameters parameters) { }

	public void CullShadowCasters(CullingResults cullingResults, ShadowCastersCullingInfos infos) { }

	[FreeFunction("PlayerEmitCanvasGeometryForCamera")]
	public static void EmitGeometryForCamera(Camera camera) { }

	private static void EmitGeometryForCamera_Injected(nint camera) { }

	public bool Equals(ScriptableRenderContext other) { }

	public override bool Equals(object obj) { }

	public void ExecuteCommandBuffer(CommandBuffer commandBuffer) { }

	[NativeMethod(ThrowsException = True)]
	private void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer) { }

	private static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, nint commandBuffer) { }

	public void ExecuteCommandBufferAsync(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	[NativeMethod(ThrowsException = True)]
	private void ExecuteCommandBufferAsync_Internal(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	private static void ExecuteCommandBufferAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, nint commandBuffer, ComputeQueueType queueType) { }

	internal void GetCameras(List<Camera> results) { }

	private void GetCameras_Internal(out List<Camera> resultList) { }

	public override int GetHashCode() { }

	public bool HasInvokeOnRenderObjectCallbacks() { }

	[FreeFunction("ScriptableRenderContext::HasInvokeOnRenderObjectCallbacks")]
	private static bool HasInvokeOnRenderObjectCallbacks_Internal() { }

	[FreeFunction("InitializeSortSettings")]
	internal static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings) { }

	private static void InitializeSortSettings_Injected(nint camera, out SortingSettings sortingSettings) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::Internal_Cull")]
	private static void Internal_Cull(ref ScriptableCullingParameters parameters, ScriptableRenderContext renderLoop, nint results) { }

	private static void Internal_Cull_Injected(ref ScriptableCullingParameters parameters, in ScriptableRenderContext renderLoop, nint results) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::Internal_CullShadowCasters")]
	private static void Internal_CullShadowCasters(ScriptableRenderContext renderLoop, nint context) { }

	private static void Internal_CullShadowCasters_Injected(in ScriptableRenderContext renderLoop, nint context) { }

	internal nint Internal_GetPtr() { }

	public void Submit() { }

	private void Submit_Internal() { }

}

