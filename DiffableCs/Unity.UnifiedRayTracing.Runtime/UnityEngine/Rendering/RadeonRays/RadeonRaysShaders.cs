namespace UnityEngine.Rendering.RadeonRays;

internal sealed class RadeonRaysShaders
{
	public ComputeShader bitHistogram; //Field offset: 0x10
	public ComputeShader blockReducePart; //Field offset: 0x18
	public ComputeShader blockScan; //Field offset: 0x20
	public ComputeShader buildHlbvh; //Field offset: 0x28
	public ComputeShader restructureBvh; //Field offset: 0x30
	public ComputeShader scatter; //Field offset: 0x38

	public RadeonRaysShaders() { }

}

