namespace UnityEngine.Rendering.UnifiedRayTracing;

public class RayTracingResources
{
	private ComputeShader <geometryPoolKernels>k__BackingField; //Field offset: 0x10
	private ComputeShader <copyBuffer>k__BackingField; //Field offset: 0x18
	private ComputeShader <copyPositions>k__BackingField; //Field offset: 0x20
	private ComputeShader <bitHistogram>k__BackingField; //Field offset: 0x28
	private ComputeShader <scatter>k__BackingField; //Field offset: 0x30
	private ComputeShader <blockReducePart>k__BackingField; //Field offset: 0x38
	private ComputeShader <blockScan>k__BackingField; //Field offset: 0x40
	private ComputeShader <buildHlbvh>k__BackingField; //Field offset: 0x48
	private ComputeShader <restructureBvh>k__BackingField; //Field offset: 0x50

	public ComputeShader bitHistogram
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader blockReducePart
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader blockScan
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader buildHlbvh
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader copyBuffer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader copyPositions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader geometryPoolKernels
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader restructureBvh
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ComputeShader scatter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RayTracingResources() { }

	public ComputeShader get_bitHistogram() { }

	public ComputeShader get_blockReducePart() { }

	public ComputeShader get_blockScan() { }

	public ComputeShader get_buildHlbvh() { }

	public ComputeShader get_copyBuffer() { }

	public ComputeShader get_copyPositions() { }

	public ComputeShader get_geometryPoolKernels() { }

	public ComputeShader get_restructureBvh() { }

	public ComputeShader get_scatter() { }

	public void LoadFromAssetBundle(AssetBundle assetBundle) { }

	public bool LoadFromRenderPipelineResources() { }

	public void set_bitHistogram(ComputeShader value) { }

	public void set_blockReducePart(ComputeShader value) { }

	public void set_blockScan(ComputeShader value) { }

	public void set_buildHlbvh(ComputeShader value) { }

	public void set_copyBuffer(ComputeShader value) { }

	public void set_copyPositions(ComputeShader value) { }

	public void set_geometryPoolKernels(ComputeShader value) { }

	public void set_restructureBvh(ComputeShader value) { }

	public void set_scatter(ComputeShader value) { }

}

