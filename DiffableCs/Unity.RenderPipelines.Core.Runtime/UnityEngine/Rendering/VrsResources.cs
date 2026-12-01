namespace UnityEngine.Rendering;

internal class VrsResources : IEquatable<VolumeParameter<T>>
{
	internal ProfilingSampler conversionProfilingSampler; //Field offset: 0x10
	internal ProfilingSampler visualizationProfilingSampler; //Field offset: 0x18
	internal GraphicsBuffer conversionLutBuffer; //Field offset: 0x20
	internal GraphicsBuffer visualizationLutBuffer; //Field offset: 0x28
	internal ComputeShader textureComputeShader; //Field offset: 0x30
	internal int textureReduceKernel; //Field offset: 0x38
	internal int textureCopyKernel; //Field offset: 0x3C
	internal Vector2Int tileSize; //Field offset: 0x40
	internal GraphicsBuffer validatedShadingRateFragmentSizeBuffer; //Field offset: 0x48
	private Shader m_VisualizationShader; //Field offset: 0x50
	private Material m_VisualizationMaterial; //Field offset: 0x58

	internal Material visualizationMaterial
	{
		 get { } //Length: 184
	}

	internal VrsResources(VrsRenderPipelineRuntimeResources resources) { }

	private void AllocFragmentSizeBuffer() { }

	public void Dispose() { }

	private void DisposeResources() { }

	protected override void Finalize() { }

	internal Material get_visualizationMaterial() { }

	private bool InitComputeShader(VrsRenderPipelineRuntimeResources resources) { }

	private void InitializeResources(VrsRenderPipelineRuntimeResources resources) { }

	private static int TryFindKernel(ComputeShader computeShader, string name) { }

}

