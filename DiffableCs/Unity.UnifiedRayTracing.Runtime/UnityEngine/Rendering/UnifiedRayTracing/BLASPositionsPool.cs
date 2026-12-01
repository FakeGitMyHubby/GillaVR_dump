namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class BLASPositionsPool : PlayFabRequestEvent<DeleteGoogleRequest>
{
	public const int VertexSizeInDwords = null; //Field offset: 0x0
	private const int intialVertexCount = null; //Field offset: 0x0
	private const uint kItemsPerWorkgroup = null; //Field offset: 0x0
	private GraphicsBuffer m_VerticesBuffer; //Field offset: 0x10
	private BlockAllocator m_VerticesAllocator; //Field offset: 0x18
	private readonly ComputeShader m_CopyPositionsShader; //Field offset: 0x38
	private readonly int m_CopyVerticesKernel; //Field offset: 0x40
	private readonly ComputeShader m_CopyShader; //Field offset: 0x48

	public GraphicsBuffer VertexBuffer
	{
		 get { } //Length: 8
	}

	public BLASPositionsPool(ComputeShader copyPositionsShader, ComputeShader copyShader) { }

	public void Add(VertexBufferChunk info, out Allocation verticesAllocation) { }

	public void Clear() { }

	public void Dispose() { }

	public GraphicsBuffer get_VertexBuffer() { }

	public void Remove(ref Allocation verticesAllocation) { }

}

