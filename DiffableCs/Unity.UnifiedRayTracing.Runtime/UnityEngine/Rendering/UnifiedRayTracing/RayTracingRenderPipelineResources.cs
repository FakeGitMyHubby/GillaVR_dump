namespace UnityEngine.Rendering.UnifiedRayTracing;

public sealed class RayTracingRenderPipelineResources : T, PlayFabRequestEvent<DeleteLobbyRequest>
{
	private int m_Version; //Field offset: 0x10
	private ComputeShader m_GeometryPoolKernels; //Field offset: 0x18
	private ComputeShader m_CopyBuffer; //Field offset: 0x20
	private ComputeShader m_CopyPositions; //Field offset: 0x28
	private ComputeShader m_BitHistogram; //Field offset: 0x30
	private ComputeShader m_BlockReducePart; //Field offset: 0x38
	private ComputeShader m_BlockScan; //Field offset: 0x40
	private ComputeShader m_BuildHlbvh; //Field offset: 0x48
	private ComputeShader m_RestructureBvh; //Field offset: 0x50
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

