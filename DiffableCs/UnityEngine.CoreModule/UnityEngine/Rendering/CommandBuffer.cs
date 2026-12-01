namespace UnityEngine.Rendering;

public class CommandBuffer : T
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	}

	public static bool ThrowOnSetRenderTarget; //Field offset: 0x0
	internal nint m_Ptr; //Field offset: 0x10

	public string name
	{
		 get { } //Length: 304
		 set { } //Length: 504
	}

	public int sizeInBytes
	{
		 get { } //Length: 80
	}

	public CommandBuffer() { }

	public void BeginRenderPass(int width, int height, int volumeDepth, int samples, NativeArray<AttachmentDescriptor> attachments, int depthAttachmentIndex, int shadingRateImageAttachmentIndex, NativeArray<SubPassDescriptor> subPasses, ReadOnlySpan<byte> debugNameUtf8) { }

	private void BeginRenderPass_Internal(int width, int height, int volumeDepth, int samples, ReadOnlySpan<AttachmentDescriptor> attachments, int depthAttachmentIndex, int shadingRateImageAttachmentIndex, ReadOnlySpan<SubPassDescriptor> subPasses, ReadOnlySpan<byte> debugNameUtf8) { }

	private static void BeginRenderPass_Internal_Injected(nint _unity_self, int width, int height, int volumeDepth, int samples, ref ManagedSpanWrapper attachments, int depthAttachmentIndex, int shadingRateImageAttachmentIndex, ref ManagedSpanWrapper subPasses, ref ManagedSpanWrapper debugNameUtf8) { }

	public void BeginSample(string name) { }

	public void BeginSample(CustomSampler sampler) { }

	private void BeginSample_CustomSampler(CustomSampler sampler) { }

	private static void BeginSample_CustomSampler_Injected(nint _unity_self, nint sampler) { }

	private static void BeginSample_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest) { }

	public void Blit(Texture source, RenderTargetIdentifier dest, Vector2 scale, Vector2 offset) { }

	private void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	private static void Blit_Identifier_Injected(nint _unity_self, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, nint mat, int pass, in Vector2 scale, in Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	private void Blit_Texture(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	private static void Blit_Texture_Injected(nint _unity_self, nint source, ref RenderTargetIdentifier dest, nint mat, int pass, in Vector2 scale, in Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure) { }

	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin) { }

	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, BuildSettings buildSettings) { }

	private static void CheckThrowOnSetRenderTarget() { }

	public void Clear() { }

	private static void Clear_Injected(nint _unity_self) { }

	public void ClearRandomWriteTargets() { }

	private static void ClearRandomWriteTargets_Injected(nint _unity_self) { }

	public void ClearRenderTarget(RTClearFlags clearFlags, Color backgroundColor, float depth = null, uint stencil = null) { }

	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth = null, uint stencil = null) { }

	public void ClearRenderTarget(RTClearFlags clearFlags, Color[] backgroundColors, float depth = null, uint stencil = null) { }

	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor) { }

	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	private void ClearRenderTargetMulti_Internal(RTClearFlags clearFlags, Color[] colors, float depth, uint stencil) { }

	private static void ClearRenderTargetMulti_Internal_Injected(nint _unity_self, RTClearFlags clearFlags, ref ManagedSpanWrapper colors, float depth, uint stencil) { }

	private void ClearRenderTargetSingle_Internal(RTClearFlags clearFlags, Color color, float depth, uint stencil) { }

	private static void ClearRenderTargetSingle_Internal_Injected(nint _unity_self, RTClearFlags clearFlags, in Color color, float depth, uint stencil) { }

	public void ConfigureFoveatedRendering(nint platformData) { }

	private static void ConfigureFoveatedRendering_Injected(nint _unity_self, nint platformData) { }

	public void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	public void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	public void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	public void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	private void CopyCounterValueCC(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	private static void CopyCounterValueCC_Injected(nint _unity_self, nint src, nint dst, uint dstOffsetBytes) { }

	private void CopyCounterValueCG(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	private static void CopyCounterValueCG_Injected(nint _unity_self, nint src, nint dst, uint dstOffsetBytes) { }

	private void CopyCounterValueGC(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	private static void CopyCounterValueGC_Injected(nint _unity_self, nint src, nint dst, uint dstOffsetBytes) { }

	private void CopyCounterValueGG(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	private static void CopyCounterValueGG_Injected(nint _unity_self, nint src, nint dst, uint dstOffsetBytes) { }

	public void CopyTexture(RenderTargetIdentifier src, int srcElement, RenderTargetIdentifier dst, int dstElement) { }

	public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, RenderTargetIdentifier dst, int dstElement, int dstMip) { }

	public void CopyTexture(RenderTargetIdentifier src, RenderTargetIdentifier dst) { }

	public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY) { }

	private void CopyTexture_Internal(ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode) { }

	private static void CopyTexture_Internal_Injected(nint _unity_self, ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode) { }

	public GraphicsFence CreateAsyncGraphicsFence() { }

	private nint CreateGPUFence_Internal(GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	private static nint CreateGPUFence_Internal_Injected(nint _unity_self, GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	public GraphicsFence CreateGraphicsFence(GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	private void DisableComputeKeyword(ComputeShader computeShader, LocalKeyword keyword) { }

	private static void DisableComputeKeyword_Injected(nint _unity_self, nint computeShader, in LocalKeyword keyword) { }

	private void DisableGlobalKeyword(GlobalKeyword keyword) { }

	private static void DisableGlobalKeyword_Injected(nint _unity_self, in GlobalKeyword keyword) { }

	public void DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	public void DisableKeyword(in GlobalKeyword keyword) { }

	public void DisableKeyword(Material material, in LocalKeyword keyword) { }

	private void DisableMaterialKeyword(Material material, LocalKeyword keyword) { }

	private static void DisableMaterialKeyword_Injected(nint _unity_self, nint material, in LocalKeyword keyword) { }

	public void DisableScissorRect() { }

	private static void DisableScissorRect_Injected(nint _unity_self) { }

	public void DisableShaderKeyword(string keyword) { }

	private static void DisableShaderKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	public void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, GraphicsBuffer argsBuffer, uint argsOffset, Camera camera = null) { }

	public void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, Camera camera = null) { }

	private void Dispose(bool disposing) { }

	public void Dispose() { }

	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count) { }

	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs) { }

	public void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties = null) { }

	public void DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, int[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	public void DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount) { }

	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount) { }

	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount) { }

	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	public void DrawRenderer(Renderer renderer, Material material) { }

	public void DrawRendererList(RendererList rendererList) { }

	private void EnableComputeKeyword(ComputeShader computeShader, LocalKeyword keyword) { }

	private static void EnableComputeKeyword_Injected(nint _unity_self, nint computeShader, in LocalKeyword keyword) { }

	private void EnableGlobalKeyword(GlobalKeyword keyword) { }

	private static void EnableGlobalKeyword_Injected(nint _unity_self, in GlobalKeyword keyword) { }

	public void EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	public void EnableKeyword(Material material, in LocalKeyword keyword) { }

	public void EnableKeyword(in GlobalKeyword keyword) { }

	private void EnableMaterialKeyword(Material material, LocalKeyword keyword) { }

	private static void EnableMaterialKeyword_Injected(nint _unity_self, nint material, in LocalKeyword keyword) { }

	public void EnableScissorRect(Rect scissor) { }

	private static void EnableScissorRect_Injected(nint _unity_self, in Rect scissor) { }

	public void EnableShaderKeyword(string keyword) { }

	private static void EnableShaderKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	public void EndRenderPass() { }

	private void EndRenderPass_Internal() { }

	private static void EndRenderPass_Internal_Injected(nint _unity_self) { }

	public void EndSample(CustomSampler sampler) { }

	public void EndSample(string name) { }

	private void EndSample_CustomSampler(CustomSampler sampler) { }

	private static void EndSample_CustomSampler_Injected(nint _unity_self, nint sampler) { }

	private static void EndSample_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	protected override void Finalize() { }

	public void GenerateMips(RenderTexture rt) { }

	public void GenerateMips(RenderTargetIdentifier rt) { }

	public string get_name() { }

	private static void get_name_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	public int get_sizeInBytes() { }

	private static int get_sizeInBytes_Injected(nint _unity_self) { }

	public void IncrementUpdateCount(RenderTargetIdentifier dest) { }

	private static void IncrementUpdateCount_Injected(nint _unity_self, in RenderTargetIdentifier dest) { }

	private static nint InitBuffer() { }

	private void Internal_BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, BuildSettings buildSettings) { }

	private static void Internal_BuildRayTracingAccelerationStructure_Injected(nint _unity_self, nint accelerationStructure, in BuildSettings buildSettings) { }

	private void Internal_DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	private static void Internal_DispatchCompute_Injected(nint _unity_self, nint computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	private void Internal_DispatchComputeIndirect(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	private static void Internal_DispatchComputeIndirect_Injected(nint _unity_self, nint computeShader, int kernelIndex, nint indirectBuffer, uint argsOffset) { }

	private void Internal_DispatchComputeIndirectGraphicsBuffer(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	private static void Internal_DispatchComputeIndirectGraphicsBuffer_Injected(nint _unity_self, nint computeShader, int kernelIndex, nint indirectBuffer, uint argsOffset) { }

	private void Internal_DispatchRays(RayTracingShader rayTracingShader, string rayGenShaderName, uint width, uint height, uint depth, Camera camera = null) { }

	private static void Internal_DispatchRays_Injected(nint _unity_self, nint rayTracingShader, ref ManagedSpanWrapper rayGenShaderName, uint width, uint height, uint depth, nint camera) { }

	private void Internal_DispatchRaysIndirect(RayTracingShader rayTracingShader, string rayGenShaderName, GraphicsBuffer argsBuffer, uint argsOffset = null, Camera camera = null) { }

	private static void Internal_DispatchRaysIndirect_Injected(nint _unity_self, nint rayTracingShader, ref ManagedSpanWrapper rayGenShaderName, nint argsBuffer, uint argsOffset, nint camera) { }

	private void Internal_DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMesh_Injected(nint _unity_self, nint mesh, in Matrix4x4 matrix, nint material, int submeshIndex, int shaderPass, nint properties) { }

	private void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMeshInstanced_Injected(nint _unity_self, nint mesh, int submeshIndex, nint material, int shaderPass, ref ManagedSpanWrapper matrices, int count, nint properties) { }

	private void Internal_DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMeshInstancedIndirect_Injected(nint _unity_self, nint mesh, int submeshIndex, nint material, int shaderPass, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawMeshInstancedIndirectGraphicsBuffer(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMeshInstancedIndirectGraphicsBuffer_Injected(nint _unity_self, nint mesh, int submeshIndex, nint material, int shaderPass, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMeshInstancedProcedural_Injected(nint _unity_self, nint mesh, int submeshIndex, nint material, int shaderPass, int count, nint properties) { }

	private void Internal_DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, int[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	private static void Internal_DrawMultipleMeshes_Injected(nint _unity_self, ref ManagedSpanWrapper matrices, Mesh[] meshes, ref ManagedSpanWrapper subsetIndices, int count, nint material, int shaderPass, nint properties) { }

	private void Internal_DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	private static void Internal_DrawOcclusionMesh_Injected(nint _unity_self, in RectInt normalizedCamViewport) { }

	private void Internal_DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProcedural_Injected(nint _unity_self, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, nint properties) { }

	private void Internal_DrawProceduralIndexed(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProceduralIndexed_Injected(nint _unity_self, nint indexBuffer, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, nint properties) { }

	private void Internal_DrawProceduralIndexedIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProceduralIndexedIndirect_Injected(nint _unity_self, nint indexBuffer, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawProceduralIndexedIndirectGraphicsBuffer(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(nint _unity_self, nint indexBuffer, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProceduralIndirect_Injected(nint _unity_self, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawProceduralIndirectGraphicsBuffer(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	private static void Internal_DrawProceduralIndirectGraphicsBuffer_Injected(nint _unity_self, in Matrix4x4 matrix, nint material, int shaderPass, MeshTopology topology, nint bufferWithArgs, int argsOffset, nint properties) { }

	private void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	private static void Internal_DrawRenderer_Injected(nint _unity_self, nint renderer, nint material, int submeshIndex, int shaderPass) { }

	private void Internal_DrawRendererList(RendererList rendererList) { }

	private static void Internal_DrawRendererList_Injected(nint _unity_self, in RendererList rendererList) { }

	private void Internal_GenerateMips(RenderTargetIdentifier rt) { }

	private static void Internal_GenerateMips_Injected(nint _unity_self, in RenderTargetIdentifier rt) { }

	private void Internal_RequestAsyncReadback_1(ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_1_Injected(nint _unity_self, nint src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_2(ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_2_Injected(nint _unity_self, nint src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_3(Texture src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_3_Injected(nint _unity_self, nint src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_4(Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_4_Injected(nint _unity_self, nint src, int mipIndex, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_5(Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_5_Injected(nint _unity_self, nint src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_6(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_6_Injected(nint _unity_self, nint src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_7(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_7_Injected(nint _unity_self, nint src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_8(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_8_Injected(nint _unity_self, nint src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_RequestAsyncReadback_9(GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	private static void Internal_RequestAsyncReadback_9_Injected(nint _unity_self, nint src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	private void Internal_SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	private static void Internal_SetComputeBufferParam_Injected(nint _unity_self, nint computeShader, int kernelIndex, int nameID, nint buffer) { }

	private void Internal_SetComputeConstantComputeBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	private static void Internal_SetComputeConstantComputeBufferParam_Injected(nint _unity_self, nint computeShader, int nameID, nint buffer, int offset, int size) { }

	private void Internal_SetComputeConstantGraphicsBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	private static void Internal_SetComputeConstantGraphicsBufferParam_Injected(nint _unity_self, nint computeShader, int nameID, nint buffer, int offset, int size) { }

	private void Internal_SetComputeFloats(ComputeShader computeShader, int nameID, float[] values) { }

	private static void Internal_SetComputeFloats_Injected(nint _unity_self, nint computeShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetComputeGraphicsBufferHandleParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	private static void Internal_SetComputeGraphicsBufferHandleParam_Injected(nint _unity_self, nint computeShader, int kernelIndex, int nameID, in GraphicsBufferHandle bufferHandle) { }

	private void Internal_SetComputeGraphicsBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	private static void Internal_SetComputeGraphicsBufferParam_Injected(nint _unity_self, nint computeShader, int kernelIndex, int nameID, nint buffer) { }

	private void Internal_SetComputeInts(ComputeShader computeShader, int nameID, int[] values) { }

	private static void Internal_SetComputeInts_Injected(nint _unity_self, nint computeShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetComputeParamsFromMaterial(ComputeShader computeShader, int kernelIndex, Material material) { }

	private static void Internal_SetComputeParamsFromMaterial_Injected(nint _unity_self, nint computeShader, int kernelIndex, nint material) { }

	private void Internal_SetComputeRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	private static void Internal_SetComputeRayTracingAccelerationStructure_Injected(nint _unity_self, nint computeShader, int kernelIndex, int nameID, nint accelerationStructure) { }

	private void Internal_SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	private static void Internal_SetComputeTextureParam_Injected(nint _unity_self, nint computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	private void Internal_SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	private static void Internal_SetRayTracingAccelerationStructure_Injected(nint _unity_self, nint rayTracingShader, int nameID, nint accelerationStructure) { }

	private void Internal_SetRayTracingComputeBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	private static void Internal_SetRayTracingComputeBufferParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, nint buffer) { }

	private void Internal_SetRayTracingConstantComputeBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	private static void Internal_SetRayTracingConstantComputeBufferParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, nint buffer, int offset, int size) { }

	private void Internal_SetRayTracingConstantGraphicsBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	private static void Internal_SetRayTracingConstantGraphicsBufferParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, nint buffer, int offset, int size) { }

	private void Internal_SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	private static void Internal_SetRayTracingFloatParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, float val) { }

	private void Internal_SetRayTracingFloats(RayTracingShader rayTracingShader, int nameID, float[] values) { }

	private static void Internal_SetRayTracingFloats_Injected(nint _unity_self, nint rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetRayTracingGraphicsBufferHandleParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	private static void Internal_SetRayTracingGraphicsBufferHandleParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, in GraphicsBufferHandle bufferHandle) { }

	private void Internal_SetRayTracingGraphicsBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	private static void Internal_SetRayTracingGraphicsBufferParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, nint buffer) { }

	private void Internal_SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	private static void Internal_SetRayTracingIntParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, int val) { }

	private void Internal_SetRayTracingInts(RayTracingShader rayTracingShader, int nameID, int[] values) { }

	private static void Internal_SetRayTracingInts_Injected(nint _unity_self, nint rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	private static void Internal_SetRayTracingMatrixArrayParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	private static void Internal_SetRayTracingMatrixParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, in Matrix4x4 val) { }

	private void Internal_SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, ref RenderTargetIdentifier rt) { }

	private static void Internal_SetRayTracingTextureParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, ref RenderTargetIdentifier rt) { }

	private void Internal_SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	private static void Internal_SetRayTracingVectorArrayParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	private void Internal_SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	private static void Internal_SetRayTracingVectorParam_Injected(nint _unity_self, nint rayTracingShader, int nameID, in Vector4 val) { }

	private void Internal_SetSinglePassStereo(SinglePassStereoMode mode) { }

	private static void Internal_SetSinglePassStereo_Injected(nint _unity_self, SinglePassStereoMode mode) { }

	private void InternalSetComputeBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	private static void InternalSetComputeBufferCounterValue_Injected(nint _unity_self, nint buffer, uint counterValue) { }

	private void InternalSetComputeBufferData(ComputeBuffer buffer, Span<byte> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetComputeBufferData_Injected(nint _unity_self, nint buffer, ref ManagedSpanWrapper data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private void InternalSetComputeBufferNativeData(ComputeBuffer buffer, nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetComputeBufferNativeData_Injected(nint _unity_self, nint buffer, nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private void InternalSetGraphicsBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	private static void InternalSetGraphicsBufferCounterValue_Injected(nint _unity_self, nint buffer, uint counterValue) { }

	private void InternalSetGraphicsBufferData(GraphicsBuffer buffer, Span<byte> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetGraphicsBufferData_Injected(nint _unity_self, nint buffer, ref ManagedSpanWrapper data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private void InternalSetGraphicsBufferNativeData(GraphicsBuffer buffer, nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetGraphicsBufferNativeData_Injected(nint _unity_self, nint buffer, nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	public void InvokeOnRenderObjectCallbacks() { }

	private void InvokeOnRenderObjectCallbacks_Internal() { }

	private static void InvokeOnRenderObjectCallbacks_Internal_Injected(nint _unity_self) { }

	public void IssuePluginCustomBlit(nint callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	private void IssuePluginCustomBlitInternal(nint callback, uint command, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	private static void IssuePluginCustomBlitInternal_Injected(nint _unity_self, nint callback, uint command, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	private void IssuePluginCustomTextureUpdateInternal(nint callback, Texture targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2) { }

	private static void IssuePluginCustomTextureUpdateInternal_Injected(nint _unity_self, nint callback, nint targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2) { }

	public void IssuePluginCustomTextureUpdateV2(nint callback, Texture targetTexture, uint userData) { }

	public void IssuePluginEvent(nint callback, int eventID) { }

	public void IssuePluginEventAndData(nint callback, int eventID, nint data) { }

	private void IssuePluginEventAndDataInternal(nint callback, int eventID, nint data) { }

	private static void IssuePluginEventAndDataInternal_Injected(nint _unity_self, nint callback, int eventID, nint data) { }

	private void IssuePluginEventInternal(nint callback, int eventID) { }

	private static void IssuePluginEventInternal_Injected(nint _unity_self, nint callback, int eventID) { }

	public void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	private static void MarkLateLatchMatrixShaderPropertyID_Injected(nint _unity_self, CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	public void NextSubPass() { }

	private void NextSubPass_Internal() { }

	private static void NextSubPass_Internal_Injected(nint _unity_self) { }

	public void Release() { }

	private void ReleaseBuffer() { }

	private static void ReleaseBuffer_Injected(nint _unity_self) { }

	public void RequestAsyncReadback(ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T> output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	public void ResetShadingRate() { }

	private void ResetShadingRate_Impl() { }

	private static void ResetShadingRate_Impl_Injected(nint _unity_self) { }

	public void set_name(string value) { }

	private static void set_name_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	public void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data) { }

	public void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetBufferData(ComputeBuffer buffer, Array data) { }

	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data) { }

	public void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetBufferData(ComputeBuffer buffer, List<T> data) { }

	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetBufferData(GraphicsBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetBufferData(GraphicsBuffer buffer, Array data) { }

	public void SetBufferData(GraphicsBuffer buffer, List<T> data) { }

	public void SetBufferData(ComputeBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBufferHandle bufferHandle) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size) { }

	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	public void SetComputeFloatParam(ComputeShader computeShader, string name, float val) { }

	public void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val) { }

	private static void SetComputeFloatParam_Injected(nint _unity_self, nint computeShader, int nameID, float val) { }

	public void SetComputeFloatParams(ComputeShader computeShader, string name, float[] values) { }

	public void SetComputeFloatParams(ComputeShader computeShader, int nameID, float[] values) { }

	public void SetComputeIntParam(ComputeShader computeShader, int nameID, int val) { }

	public void SetComputeIntParam(ComputeShader computeShader, string name, int val) { }

	private static void SetComputeIntParam_Injected(nint _unity_self, nint computeShader, int nameID, int val) { }

	public void SetComputeIntParams(ComputeShader computeShader, string name, int[] values) { }

	public void SetComputeIntParams(ComputeShader computeShader, int nameID, int[] values) { }

	private void SetComputeKeyword(ComputeShader computeShader, LocalKeyword keyword, bool value) { }

	private static void SetComputeKeyword_Injected(nint _unity_self, nint computeShader, in LocalKeyword keyword, bool value) { }

	public void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Matrix4x4[] values) { }

	public void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Matrix4x4[] values) { }

	private static void SetComputeMatrixArrayParam_Injected(nint _unity_self, nint computeShader, int nameID, ref ManagedSpanWrapper values) { }

	public void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val) { }

	public void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val) { }

	private static void SetComputeMatrixParam_Injected(nint _unity_self, nint computeShader, int nameID, in Matrix4x4 val) { }

	public void SetComputeParamsFromMaterial(ComputeShader computeShader, int kernelIndex, Material material) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel) { }

	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel) { }

	public void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Vector4[] values) { }

	public void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Vector4[] values) { }

	private static void SetComputeVectorArrayParam_Injected(nint _unity_self, nint computeShader, int nameID, ref ManagedSpanWrapper values) { }

	public void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val) { }

	public void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val) { }

	private static void SetComputeVectorParam_Injected(nint _unity_self, nint computeShader, int nameID, in Vector4 val) { }

	public void SetExecutionFlags(CommandBufferExecutionFlags flags) { }

	private static void SetExecutionFlags_Injected(nint _unity_self, CommandBufferExecutionFlags flags) { }

	public void SetFoveatedRenderingMode(FoveatedRenderingMode foveatedRenderingMode) { }

	private static void SetFoveatedRenderingMode_Injected(nint _unity_self, FoveatedRenderingMode foveatedRenderingMode) { }

	public void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	public void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	public void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	public void SetGlobalBuffer(string name, ComputeBuffer value) { }

	private void SetGlobalBufferInternal(int nameID, ComputeBuffer value) { }

	private static void SetGlobalBufferInternal_Injected(nint _unity_self, int nameID, nint value) { }

	public void SetGlobalColor(int nameID, Color value) { }

	public void SetGlobalColor(string name, Color value) { }

	private static void SetGlobalColor_Injected(nint _unity_self, int nameID, in Color value) { }

	public void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size) { }

	public void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size) { }

	public void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	public void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size) { }

	private void SetGlobalConstantBufferInternal(ComputeBuffer buffer, int nameID, int offset, int size) { }

	private static void SetGlobalConstantBufferInternal_Injected(nint _unity_self, nint buffer, int nameID, int offset, int size) { }

	private void SetGlobalConstantGraphicsBufferInternal(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	private static void SetGlobalConstantGraphicsBufferInternal_Injected(nint _unity_self, nint buffer, int nameID, int offset, int size) { }

	public void SetGlobalDepthBias(float bias, float slopeBias) { }

	private static void SetGlobalDepthBias_Injected(nint _unity_self, float bias, float slopeBias) { }

	public void SetGlobalFloat(int nameID, float value) { }

	public void SetGlobalFloat(string name, float value) { }

	private static void SetGlobalFloat_Injected(nint _unity_self, int nameID, float value) { }

	public void SetGlobalFloatArray(int nameID, float[] values) { }

	public void SetGlobalFloatArray(string propertyName, List<float> values) { }

	public void SetGlobalFloatArray(string propertyName, float[] values) { }

	public void SetGlobalFloatArray(int nameID, List<float> values) { }

	private static void SetGlobalFloatArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	private void SetGlobalFloatArrayListImpl(int nameID, ReadOnlySpan<float> values) { }

	private static void SetGlobalFloatArrayListImpl_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	private void SetGlobalGraphicsBufferInternal(int nameID, GraphicsBuffer value) { }

	private static void SetGlobalGraphicsBufferInternal_Injected(nint _unity_self, int nameID, nint value) { }

	public void SetGlobalInt(string name, int value) { }

	public void SetGlobalInt(int nameID, int value) { }

	private static void SetGlobalInt_Injected(nint _unity_self, int nameID, int value) { }

	public void SetGlobalInteger(int nameID, int value) { }

	public void SetGlobalInteger(string name, int value) { }

	private static void SetGlobalInteger_Injected(nint _unity_self, int nameID, int value) { }

	private void SetGlobalKeyword(GlobalKeyword keyword, bool value) { }

	private static void SetGlobalKeyword_Injected(nint _unity_self, in GlobalKeyword keyword, bool value) { }

	public void SetGlobalMatrix(string name, Matrix4x4 value) { }

	public void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	private static void SetGlobalMatrix_Injected(nint _unity_self, int nameID, in Matrix4x4 value) { }

	public void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values) { }

	public void SetGlobalMatrixArray(string propertyName, Matrix4x4[] values) { }

	public void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	public void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	private static void SetGlobalMatrixArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	private void SetGlobalMatrixArrayListImpl(int nameID, ReadOnlySpan<Matrix4x4> values) { }

	private static void SetGlobalMatrixArrayListImpl_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetGlobalTexture(string name, RenderTargetIdentifier value) { }

	public void SetGlobalTexture(string name, RenderTargetIdentifier value, RenderTextureSubElement element) { }

	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value) { }

	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element) { }

	private void SetGlobalTexture_Impl(int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element) { }

	private static void SetGlobalTexture_Impl_Injected(nint _unity_self, int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element) { }

	public void SetGlobalVector(int nameID, Vector4 value) { }

	public void SetGlobalVector(string name, Vector4 value) { }

	private static void SetGlobalVector_Injected(nint _unity_self, int nameID, in Vector4 value) { }

	public void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	public void SetGlobalVectorArray(string propertyName, Vector4[] values) { }

	public void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	public void SetGlobalVectorArray(string propertyName, List<Vector4> values) { }

	private static void SetGlobalVectorArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	private void SetGlobalVectorArrayListImpl(int nameID, ReadOnlySpan<Vector4> values) { }

	private static void SetGlobalVectorArrayListImpl_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetInstanceMultiplier(uint multiplier) { }

	private static void SetInstanceMultiplier_Injected(nint _unity_self, uint multiplier) { }

	public void SetInvertCulling(bool invertCulling) { }

	private static void SetInvertCulling_Injected(nint _unity_self, bool invertCulling) { }

	public void SetKeyword(in GlobalKeyword keyword, bool value) { }

	public void SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	public void SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	public void SetLateLatchProjectionMatrices(Matrix4x4[] projectionMat) { }

	private static void SetLateLatchProjectionMatrices_Injected(nint _unity_self, ref ManagedSpanWrapper projectionMat) { }

	private void SetMaterialKeyword(Material material, LocalKeyword keyword, bool value) { }

	private static void SetMaterialKeyword_Injected(nint _unity_self, nint material, in LocalKeyword keyword, bool value) { }

	public void SetRandomWriteTarget(int index, RenderTargetIdentifier rt) { }

	public void SetRandomWriteTarget(int index, ComputeBuffer buffer, bool preserveCounterValue) { }

	public void SetRandomWriteTarget(int index, GraphicsBuffer buffer) { }

	public void SetRandomWriteTarget(int index, GraphicsBuffer buffer, bool preserveCounterValue) { }

	public void SetRandomWriteTarget(int index, ComputeBuffer buffer) { }

	private void SetRandomWriteTarget_Buffer(int index, ComputeBuffer uav, bool preserveCounterValue) { }

	private static void SetRandomWriteTarget_Buffer_Injected(nint _unity_self, int index, nint uav, bool preserveCounterValue) { }

	private void SetRandomWriteTarget_GraphicsBuffer(int index, GraphicsBuffer uav, bool preserveCounterValue) { }

	private static void SetRandomWriteTarget_GraphicsBuffer_Injected(nint _unity_self, int index, nint uav, bool preserveCounterValue) { }

	private void SetRandomWriteTarget_Texture(int index, ref RenderTargetIdentifier rt) { }

	private static void SetRandomWriteTarget_Texture_Injected(nint _unity_self, int index, ref RenderTargetIdentifier rt) { }

	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBufferHandle bufferHandle) { }

	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size) { }

	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, string name, float val) { }

	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, int nameID, float[] values) { }

	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, string name, float[] values) { }

	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, string name, int val) { }

	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, int nameID, int[] values) { }

	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, string name, int[] values) { }

	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, string name, Matrix4x4[] values) { }

	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, string name, Matrix4x4 val) { }

	public void SetRayTracingShaderPass(RayTracingShader rayTracingShader, string passName) { }

	private static void SetRayTracingShaderPass_Injected(nint _unity_self, nint rayTracingShader, ref ManagedSpanWrapper passName) { }

	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, string name, RenderTargetIdentifier rt) { }

	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, RenderTargetIdentifier rt) { }

	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, string name, Vector4[] values) { }

	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, string name, Vector4 val) { }

	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace) { }

	public void SetRenderTarget(RenderTargetBinding binding) { }

	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel) { }

	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	public void SetRenderTarget(RenderTargetBinding binding, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace) { }

	public void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth) { }

	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	public void SetRenderTarget(RenderTargetIdentifier rt) { }

	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel) { }

	private void SetRenderTargetColorDepth_Internal(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	private static void SetRenderTargetColorDepth_Internal_Injected(nint _unity_self, in RenderTargetIdentifier color, in RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	private void SetRenderTargetColorDepthSubtarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	private static void SetRenderTargetColorDepthSubtarget_Injected(nint _unity_self, in RenderTargetIdentifier color, in RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	private void SetRenderTargetMulti_Internal(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	private static void SetRenderTargetMulti_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper colors, in RenderTargetIdentifier depth, ref ManagedSpanWrapper colorLoadActions, ref ManagedSpanWrapper colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	private void SetRenderTargetMultiSubtarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	private static void SetRenderTargetMultiSubtarget_Injected(nint _unity_self, ref ManagedSpanWrapper colors, in RenderTargetIdentifier depth, ref ManagedSpanWrapper colorLoadActions, ref ManagedSpanWrapper colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	private static void SetRenderTargetSingle_Internal_Injected(nint _unity_self, in RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	private void SetShadingRateCombiner_Impl(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	private static void SetShadingRateCombiner_Impl_Injected(nint _unity_self, ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	private void SetShadingRateFragmentSize_Impl(ShadingRateFragmentSize shadingRateFragmentSize) { }

	private static void SetShadingRateFragmentSize_Impl_Injected(nint _unity_self, ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImage(in RenderTargetIdentifier shadingRateImage) { }

	private void SetShadingRateImage_Impl(in RenderTargetIdentifier shadingRateImage) { }

	private static void SetShadingRateImage_Impl_Injected(nint _unity_self, in RenderTargetIdentifier shadingRateImage) { }

	public void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	private void SetShadowSamplingMode_Impl(ref RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	private static void SetShadowSamplingMode_Impl_Injected(nint _unity_self, ref RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	public void SetSinglePassStereo(SinglePassStereoMode mode) { }

	public void SetupCameraProperties(Camera camera) { }

	private void SetupCameraProperties_Internal(Camera camera) { }

	private static void SetupCameraProperties_Internal_Injected(nint _unity_self, nint camera) { }

	public void SetViewport(Rect pixelRect) { }

	private static void SetViewport_Injected(nint _unity_self, in Rect pixelRect) { }

	public void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	private static void SetViewProjectionMatrices_Injected(nint _unity_self, in Matrix4x4 view, in Matrix4x4 proj) { }

	public void SetWireframe(bool enable) { }

	private static void SetWireframe_Injected(nint _unity_self, bool enable) { }

	public void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType) { }

	private static void UnmarkLateLatchMatrix_Injected(nint _unity_self, CameraLateLatchMatrixType matrixPropertyType) { }

	private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	private static bool ValidateAgainstExecutionFlags_Injected(nint _unity_self, CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	public void WaitAllAsyncReadbackRequests() { }

	private static void WaitAllAsyncReadbackRequests_Injected(nint _unity_self) { }

	public void WaitOnAsyncGraphicsFence(GraphicsFence fence, SynchronisationStageFlags stage) { }

	private void WaitOnGPUFence_Internal(nint fencePtr, SynchronisationStageFlags stage) { }

	private static void WaitOnGPUFence_Internal_Injected(nint _unity_self, nint fencePtr, SynchronisationStageFlags stage) { }

}

