namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: GPU Resident Drawers", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class GPUResidentDrawerResources : T, IEnumerable<T>
{
	private static class Strings
	{
		public static readonly string drawerModeDisabled; //Field offset: 0x0
		public static readonly string allowInEditModeDisabled; //Field offset: 0x8
		public static readonly string notGPUResidentRenderPipeline; //Field offset: 0x10
		public static readonly string rawBufferNotSupportedByPlatform; //Field offset: 0x18
		public static readonly string kernelNotPresent; //Field offset: 0x20
		public static readonly string batchRendererGroupShaderStrippingModeInvalid; //Field offset: 0x28
		public static readonly string visionOSNotSupported; //Field offset: 0x30

		private static Strings() { }

	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferCopyKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_InstanceDataBufferCopyKernels; //Field offset: 0x18
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferUploadKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_InstanceDataBufferUploadKernels; //Field offset: 0x20
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/InstanceTransformUpdateKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_TransformUpdaterKernels; //Field offset: 0x28
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/InstanceWindDataUpdateKernels.compute", 0)]
	[SerializeField]
	public ComputeShader m_WindDataUpdaterKernels; //Field offset: 0x30
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_OccluderDepthPyramidKernels; //Field offset: 0x38
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/InstanceOcclusionCullingKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_InstanceOcclusionCullingKernels; //Field offset: 0x40
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/OcclusionCullingDebug.compute", 0)]
	[SerializeField]
	private ComputeShader m_OcclusionCullingDebugKernels; //Field offset: 0x48
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/DebugOcclusionTest.shader", 0)]
	[SerializeField]
	private Shader m_DebugOcclusionTestPS; //Field offset: 0x50
	[ResourcePath("Runtime/RenderPipelineResources/GPUDriven/DebugOccluder.shader", 0)]
	[SerializeField]
	private Shader m_DebugOccluderPS; //Field offset: 0x58

	public Shader debugOccluderPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader debugOcclusionTestPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader instanceDataBufferCopyKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader instanceDataBufferUploadKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader instanceOcclusionCullingKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader occluderDepthPyramidKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader occlusionCullingDebugKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader transformUpdaterKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public ComputeShader windDataUpdaterKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public GPUResidentDrawerResources() { }

	public Shader get_debugOccluderPS() { }

	public Shader get_debugOcclusionTestPS() { }

	public ComputeShader get_instanceDataBufferCopyKernels() { }

	public ComputeShader get_instanceDataBufferUploadKernels() { }

	public ComputeShader get_instanceOcclusionCullingKernels() { }

	public ComputeShader get_occluderDepthPyramidKernels() { }

	public ComputeShader get_occlusionCullingDebugKernels() { }

	public ComputeShader get_transformUpdaterKernels() { }

	public ComputeShader get_windDataUpdaterKernels() { }

	public void set_debugOccluderPS(Shader value) { }

	public void set_debugOcclusionTestPS(Shader value) { }

	public void set_instanceDataBufferCopyKernels(ComputeShader value) { }

	public void set_instanceDataBufferUploadKernels(ComputeShader value) { }

	public void set_instanceOcclusionCullingKernels(ComputeShader value) { }

	public void set_occluderDepthPyramidKernels(ComputeShader value) { }

	public void set_occlusionCullingDebugKernels(ComputeShader value) { }

	public void set_transformUpdaterKernels(ComputeShader value) { }

	public void set_windDataUpdaterKernels(ComputeShader value) { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

