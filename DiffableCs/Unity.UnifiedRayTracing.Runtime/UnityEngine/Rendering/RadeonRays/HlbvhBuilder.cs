namespace UnityEngine.Rendering.RadeonRays;

internal class HlbvhBuilder
{
	private struct Triangle
	{
		public float3 v0; //Field offset: 0x0
		public float3 v1; //Field offset: 0xC
		public float3 v2; //Field offset: 0x18

	}

	private const uint kTrianglesPerThread = null; //Field offset: 0x0
	private const uint kGroupSize = null; //Field offset: 0x0
	private const uint kTrianglesPerGroup = null; //Field offset: 0x0
	private readonly ComputeShader shaderBuildHlbvh; //Field offset: 0x10
	private readonly int kernelInit; //Field offset: 0x18
	private readonly int kernelCalculateAabb; //Field offset: 0x1C
	private readonly int kernelCalculateMortonCodes; //Field offset: 0x20
	private readonly int kernelBuildTreeBottomUp; //Field offset: 0x24
	private readonly RadixSort radixSort; //Field offset: 0x28

	public HlbvhBuilder(RadeonRaysShaders shaders) { }

	private void BindKernelArguments(CommandBuffer cmd, int kernel, GraphicsBuffer vertices, GraphicsBuffer indices, GraphicsBuffer scratch, ScratchBufferLayout scratchLayout, BottomLevelLevelAccelStruct result, bool setSortedCodes) { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer vertices, int verticesOffset, uint vertexStride, GraphicsBuffer indices, int indicesOffset, int baseIndex, IndexFormat indexFormat, uint triangleCount, GraphicsBuffer scratch, in BottomLevelLevelAccelStruct result) { }

	public static uint GetBvhNodeCount(uint leafCount) { }

	public uint GetResultDataSizeInDwords(uint triangleCount) { }

	public uint GetScratchDataSizeInDwords(uint triangleCount) { }

}

