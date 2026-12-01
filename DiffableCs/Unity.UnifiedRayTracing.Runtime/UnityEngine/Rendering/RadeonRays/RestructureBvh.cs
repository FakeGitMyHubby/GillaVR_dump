namespace UnityEngine.Rendering.RadeonRays;

internal sealed class RestructureBvh : PlayFabRequestEvent<DeleteFacebookRequest>
{
	private struct ScratchBufferLayout
	{
		public uint Aabb; //Field offset: 0x0
		public uint MortonCodes; //Field offset: 0x4
		public uint PrimitiveRefs; //Field offset: 0x8
		public uint SortedMortonCodes; //Field offset: 0xC
		public uint SortedPrimitiveRefs; //Field offset: 0x10
		public uint SortMemory; //Field offset: 0x14
		public uint InternalNodeRange; //Field offset: 0x18
		public uint TotalSize; //Field offset: 0x1C

		public static ScratchBufferLayout Create(uint instanceCount) { }

		private uint Reserve(uint size) { }

	}

	private const int numIterations = null; //Field offset: 0x0
	private const uint kGroupSize = null; //Field offset: 0x0
	private const uint kTrianglesPerThread = null; //Field offset: 0x0
	private const uint kTrianglesPerGroup = null; //Field offset: 0x0
	private const uint kMinPrimitivesPerTreelet = null; //Field offset: 0x0
	private const int kMaxThreadGroupsPerDispatch = null; //Field offset: 0x0
	private readonly ComputeShader shader; //Field offset: 0x10
	private readonly int kernelInitPrimitiveCounts; //Field offset: 0x18
	private readonly int kernelFindTreeletRoots; //Field offset: 0x1C
	private readonly int kernelRestructure; //Field offset: 0x20
	private readonly int kernelPrepareTreeletsDispatchSize; //Field offset: 0x24
	private readonly GraphicsBuffer treeletDispatchIndirectBuffer; //Field offset: 0x28

	public RestructureBvh(RadeonRaysShaders shaders) { }

	private void BindKernelArguments(CommandBuffer cmd, int kernel, GraphicsBuffer vertices, GraphicsBuffer scratch, BottomLevelLevelAccelStruct result) { }

	public void Dispose() { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer vertices, int verticesOffset, uint vertexStride, uint triangleCount, GraphicsBuffer scratch, in BottomLevelLevelAccelStruct result) { }

	public static uint GetBvhNodeCount(uint leafCount) { }

	public ulong GetScratchDataSizeInDwords(uint triangleCount) { }

}

