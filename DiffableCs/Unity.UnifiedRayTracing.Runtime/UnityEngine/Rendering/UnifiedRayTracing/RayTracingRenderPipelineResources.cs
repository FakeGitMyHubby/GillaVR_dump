namespace UnityEngine.Rendering.UnifiedRayTracing;

[CategoryInfo(Name = "R: Unified Ray Tracing", Order = 1000)]
[HideInInspector]
[MovedFrom(True, "UnityEngine.Rendering.UnifiedRayTracing", "Unity.Rendering.LightTransport.Runtime", null)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
public sealed class RayTracingRenderPipelineResources : IEnumerator<ActionEventPtr>, T
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Runtime/UnifiedRayTracing/Common/GeometryPool/GeometryPoolKernels.compute", 0)]
	[SerializeField]
	private ComputeShader m_GeometryPoolKernels; //Field offset: 0x18
	[ResourcePath("Runtime/UnifiedRayTracing/Common/Utilities/CopyBuffer.compute", 0)]
	[SerializeField]
	private ComputeShader m_CopyBuffer; //Field offset: 0x20
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/copyPositions.compute", 0)]
	[SerializeField]
	private ComputeShader m_CopyPositions; //Field offset: 0x28
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/bit_histogram.compute", 0)]
	[SerializeField]
	private ComputeShader m_BitHistogram; //Field offset: 0x30
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/block_reduce_part.compute", 0)]
	[SerializeField]
	private ComputeShader m_BlockReducePart; //Field offset: 0x38
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/block_scan.compute", 0)]
	[SerializeField]
	private ComputeShader m_BlockScan; //Field offset: 0x40
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/build_hlbvh.compute", 0)]
	[SerializeField]
	private ComputeShader m_BuildHlbvh; //Field offset: 0x48
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/restructure_bvh.compute", 0)]
	[SerializeField]
	private ComputeShader m_RestructureBvh; //Field offset: 0x50
	[ResourcePath("Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/scatter.compute", 0)]
	[SerializeField]
	private ComputeShader m_Scatter; //Field offset: 0x58

	public ComputeShader BitHistogram
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader BlockReducePart
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader BlockScan
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader BuildHlbvh
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader CopyBuffer
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader CopyPositions
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader GeometryPoolKernels
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader RestructureBvh
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader Scatter
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public RayTracingRenderPipelineResources() { }

	public ComputeShader get_BitHistogram() { }

	public ComputeShader get_BlockReducePart() { }

	public ComputeShader get_BlockScan() { }

	public ComputeShader get_BuildHlbvh() { }

	public ComputeShader get_CopyBuffer() { }

	public ComputeShader get_CopyPositions() { }

	public ComputeShader get_GeometryPoolKernels() { }

	public ComputeShader get_RestructureBvh() { }

	public ComputeShader get_Scatter() { }

	public int get_version() { }

	public void set_BitHistogram(ComputeShader value) { }

	public void set_BlockReducePart(ComputeShader value) { }

	public void set_BlockScan(ComputeShader value) { }

	public void set_BuildHlbvh(ComputeShader value) { }

	public void set_CopyBuffer(ComputeShader value) { }

	public void set_CopyPositions(ComputeShader value) { }

	public void set_GeometryPoolKernels(ComputeShader value) { }

	public void set_RestructureBvh(ComputeShader value) { }

	public void set_Scatter(ComputeShader value) { }

}

