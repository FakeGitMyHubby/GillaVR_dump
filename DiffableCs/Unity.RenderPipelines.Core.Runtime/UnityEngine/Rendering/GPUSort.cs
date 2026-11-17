namespace UnityEngine.Rendering;

public struct GPUSort
{
	public struct Args
	{
		public uint count; //Field offset: 0x0
		public uint maxDepth; //Field offset: 0x4
		public GraphicsBuffer inputKeys; //Field offset: 0x8
		public GraphicsBuffer inputValues; //Field offset: 0x10
		public SupportResources resources; //Field offset: 0x18
		internal int workGroupCount; //Field offset: 0x28

	}

	public struct RenderGraphResources
	{
		public BufferHandle sortBufferKeys; //Field offset: 0x0
		public BufferHandle sortBufferValues; //Field offset: 0xC

		[Obsolete("This Create signature is deprecated and will be removed in the future. Please use Create(IBaseRenderGraphBuilder) instead. #from(6000.3)")]
		public static RenderGraphResources Create(int count, RenderGraph renderGraph, RenderGraphBuilder builder) { }

		public static RenderGraphResources Create(int count, RenderGraph renderGraph, IBaseRenderGraphBuilder builder) { }

	}

	private static class ShaderIDs
	{
		public static readonly int _InputBuffer; //Field offset: 0x0
		public static readonly int _OutputBuffer; //Field offset: 0x4
		public static readonly int _InputCountBuffer; //Field offset: 0x8
		public static readonly int _TotalLevelsBuffer; //Field offset: 0xC
		public static readonly int _OutputTotalLevelsBuffer; //Field offset: 0x10
		public static readonly int _OutputDispatchLevelArgsBuffer; //Field offset: 0x14
		public static readonly int _LevelsOffsetsBuffer; //Field offset: 0x18
		public static readonly int _OutputLevelsOffsetsBuffer; //Field offset: 0x1C
		public static readonly int _PrefixSumIntArgs; //Field offset: 0x20

		private static ShaderIDs() { }

	}

	public struct SupportResources
	{
		public GraphicsBuffer sortBufferKeys; //Field offset: 0x0
		public GraphicsBuffer sortBufferValues; //Field offset: 0x8

		public void Dispose() { }

		public static SupportResources Load(RenderGraphResources renderGraphResources) { }

	}

	public struct SystemResources
	{
		public ComputeShader computeAsset; //Field offset: 0x0

	}

	private const uint kWorkGroupSize = null; //Field offset: 0x0
	private LocalKeyword[] m_Keywords; //Field offset: 0x0
	private SystemResources resources; //Field offset: 0x8

	public GPUSort(SystemResources resources) { }

	private void CopyBuffer(CommandBuffer cmd, GraphicsBuffer src, GraphicsBuffer dst) { }

	public void Dispatch(IComputeCommandBuffer cmd, Args args) { }

	public void Dispatch(CommandBuffer cmd, Args args) { }

	private void DispatchStage(CommandBuffer cmd, Args args, uint h, Stage stage) { }

	internal static int DivRoundUp(int x, int y) { }

}

