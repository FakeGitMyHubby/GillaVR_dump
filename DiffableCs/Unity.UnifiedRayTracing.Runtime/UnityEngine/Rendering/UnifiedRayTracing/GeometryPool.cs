namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class GeometryPool : PlayFabRequestEvent<DeleteFilesRequest>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RTInstance, RTInstance> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal RTInstance <NextFrame>b__22_0(RTInstance instance) { }

	}

	public struct GeometrySlot
	{
		public static readonly GeometrySlot Invalid; //Field offset: 0x0
		public uint refCount; //Field offset: 0x0
		public uint hash; //Field offset: 0x4
		public Allocation meshChunkTableAlloc; //Field offset: 0x8
		public NativeArray<MeshChunk> meshChunks; //Field offset: 0x18
		public bool hasGPUData; //Field offset: 0x28

		public bool valid
		{
			 get { } //Length: 92
		}

		private static GeometrySlot() { }

		public bool get_valid() { }

	}

	private struct GeoPoolEntrySlot
	{
		public static readonly GeoPoolEntrySlot Invalid; //Field offset: 0x0
		public uint refCount; //Field offset: 0x0
		public uint hash; //Field offset: 0x4
		public int geoSlotHandle; //Field offset: 0x8

		public bool valid
		{
			 get { } //Length: 16
		}

		private static GeoPoolEntrySlot() { }

		public bool get_valid() { }

	}

	private static class GeoPoolShaderIDs
	{
		public static readonly int _InputIBBaseOffset; //Field offset: 0x0
		public static readonly int _DispatchIndexOffset; //Field offset: 0x4
		public static readonly int _InputIBCount; //Field offset: 0x8
		public static readonly int _OutputIBOffset; //Field offset: 0xC
		public static readonly int _InputFirstVertex; //Field offset: 0x10
		public static readonly int _InputIndexBuffer; //Field offset: 0x14
		public static readonly int _OutputIndexBuffer; //Field offset: 0x18
		public static readonly int _InputVBCount; //Field offset: 0x1C
		public static readonly int _InputBaseVertexOffset; //Field offset: 0x20
		public static readonly int _DispatchVertexOffset; //Field offset: 0x24
		public static readonly int _OutputVBSize; //Field offset: 0x28
		public static readonly int _OutputVBOffset; //Field offset: 0x2C
		public static readonly int _InputPosBufferStride; //Field offset: 0x30
		public static readonly int _InputPosBufferOffset; //Field offset: 0x34
		public static readonly int _InputUv0BufferStride; //Field offset: 0x38
		public static readonly int _InputUv0BufferOffset; //Field offset: 0x3C
		public static readonly int _InputUv1BufferStride; //Field offset: 0x40
		public static readonly int _InputUv1BufferOffset; //Field offset: 0x44
		public static readonly int _InputNormalBufferStride; //Field offset: 0x48
		public static readonly int _InputNormalBufferOffset; //Field offset: 0x4C
		public static readonly int _PosBuffer; //Field offset: 0x50
		public static readonly int _Uv0Buffer; //Field offset: 0x54
		public static readonly int _Uv1Buffer; //Field offset: 0x58
		public static readonly int _NormalBuffer; //Field offset: 0x5C
		public static readonly int _OutputVB; //Field offset: 0x60
		public static readonly int _AttributesMask; //Field offset: 0x64

		private static GeoPoolShaderIDs() { }

	}

	public struct MeshChunk
	{
		public Allocation vertexAlloc; //Field offset: 0x0
		public Allocation indexAlloc; //Field offset: 0xC

		public static MeshChunk Invalid
		{
			 get { } //Length: 144
		}

		public GeoPoolMeshChunk EncodeGPUEntry() { }

		public static MeshChunk get_Invalid() { }

	}

	private const int kMaxThreadGroupsPerDispatch = null; //Field offset: 0x0
	private const int kThreadGroupSize = null; //Field offset: 0x0
	private const int InvalidHandle = null; //Field offset: 0x0
	private const Target VertexBufferTarget = null; //Field offset: 0x0
	private const Target IndexBufferTarget = null; //Field offset: 0x0
	private GraphicsBuffer m_GlobalIndexBuffer; //Field offset: 0x10
	private GraphicsBuffer m_GlobalVertexBuffer; //Field offset: 0x18
	private GraphicsBuffer m_GlobalMeshChunkTableEntryBuffer; //Field offset: 0x20
	private readonly GraphicsBuffer m_DummyBuffer; //Field offset: 0x28
	private int m_MaxVertCounts; //Field offset: 0x30
	private int m_MaxIndexCounts; //Field offset: 0x34
	private int m_MaxMeshChunkTableEntriesCount; //Field offset: 0x38
	private BlockAllocator m_VertexAllocator; //Field offset: 0x40
	private BlockAllocator m_IndexAllocator; //Field offset: 0x60
	private BlockAllocator m_MeshChunkTableAllocator; //Field offset: 0x80
	private NativeParallelHashMap<uint, int> m_MeshHashToGeoSlot; //Field offset: 0xA0
	private List<GeometrySlot> m_GeoSlots; //Field offset: 0xB0
	private NativeList<int> m_FreeGeoSlots; //Field offset: 0xB8
	private NativeParallelHashMap<uint, GeometryPoolHandle> m_GeoPoolEntryHashToSlot; //Field offset: 0xC0
	private NativeList<GeoPoolEntrySlot> m_GeoPoolEntrySlots; //Field offset: 0xD0
	private NativeList<GeometryPoolHandle> m_FreeGeoPoolEntrySlots; //Field offset: 0xD8
	private readonly List<GraphicsBuffer> m_InputBufferReferences; //Field offset: 0xE0
	private readonly ComputeShader m_CopyShader; //Field offset: 0xE8
	private ComputeShader m_GeometryPoolKernelsCS; //Field offset: 0xF0
	private int m_KernelMainUpdateIndexBuffer16; //Field offset: 0xF8
	private int m_KernelMainUpdateIndexBuffer32; //Field offset: 0xFC
	private int m_KernelMainUpdateVertexBuffer; //Field offset: 0x100
	private readonly CommandBuffer m_CmdBuffer; //Field offset: 0x108
	private bool m_MustClearCmdBuffer; //Field offset: 0x110
	private int m_PendingCmds; //Field offset: 0x114

	public GraphicsBuffer globalIndexBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer globalMeshChunkTableEntryBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer globalVertexBuffer
	{
		 get { } //Length: 8
	}

	public int globalVertexBufferStrideBytes
	{
		 get { } //Length: 8
	}

	public int indicesCount
	{
		 get { } //Length: 8
	}

	public int meshChunkTablesEntryCount
	{
		 get { } //Length: 8
	}

	public int verticesCount
	{
		 get { } //Length: 8
	}

	public GeometryPool(in GeometryPoolDesc desc, ComputeShader geometryPoolShader, ComputeShader copyShader) { }

	private void AddIndexUpdateCommand(CommandBuffer cmdBuffer, IndexFormat inputFormat, in GraphicsBuffer inputBuffer, in Allocation location, int firstVertex, int inputOffset, int indexCount, int outputOffset, GraphicsBuffer outputIdxBuffer) { }

	private void AddVertexUpdateCommand(CommandBuffer cmdBuffer, int baseVertexOffset, in VertexBufferAttribInfo pos, in VertexBufferAttribInfo uv0, in VertexBufferAttribInfo uv1, in VertexBufferAttribInfo n, in Allocation location, GraphicsBuffer outputVertexBuffer) { }

	private CommandBuffer AllocateCommandBuffer() { }

	private bool AllocateGeo(Mesh mesh, out int allocationHandle) { }

	private int CalcIndexCount(int bufferByteSize) { }

	private int CalcMeshChunkTablesCount(int bufferByteSize) { }

	private uint CalculateClusterHash(Mesh mesh, GeometryPoolSubmeshData[] submeshData) { }

	private int CalcVertexCount(int bufferByteSize) { }

	private void DeallocateGeometrySlot(ref GeometrySlot slot) { }

	private void DeallocateGeometrySlot(int geoSlotHandle) { }

	private void DeallocateGeoPoolEntrySlot(GeometryPoolHandle handle) { }

	private void DeallocateGeoPoolEntrySlot(ref GeoPoolEntrySlot geoPoolEntrySlot) { }

	public void Dispose() { }

	private void DisposeInputBuffers() { }

	private static int DivUp(int x, int y) { }

	private static int FindSubmeshEntryInDesc(int submeshIndex, in GeometryPoolSubmeshData[] submeshData) { }

	private uint FNVHash(uint prevHash, uint dword) { }

	public GraphicsBuffer get_globalIndexBuffer() { }

	public GraphicsBuffer get_globalMeshChunkTableEntryBuffer() { }

	public GraphicsBuffer get_globalVertexBuffer() { }

	public int get_globalVertexBufferStrideBytes() { }

	public int get_indicesCount() { }

	public int get_meshChunkTablesEntryCount() { }

	public int get_verticesCount() { }

	public GeometrySlot GetEntryGeomAllocation(GeometryPoolHandle handle) { }

	public GeometryPoolEntryInfo GetEntryInfo(GeometryPoolHandle handle) { }

	private int GetFormatByteCount(VertexAttributeFormat format) { }

	public GeometryPoolHandle GetHandle(Mesh mesh) { }

	public static int GetIndexByteSize() { }

	public int GetInstanceGeometryIndex(Mesh mesh) { }

	public static int GetMeshChunkTableEntryByteSize() { }

	public static int GetVertexByteSize() { }

	private GraphicsBuffer LoadIndexBuffer(Mesh mesh) { }

	private void LoadKernels(ComputeShader geometryPoolShader) { }

	private void LoadVertexAttribInfo(Mesh mesh, VertexAttribute attribute, out VertexBufferAttribInfo output) { }

	public bool Register(Mesh mesh, out GeometryPoolHandle outHandle) { }

	public bool Register(in GeometryPoolEntryDesc entryDesc, out GeometryPoolHandle outHandle) { }

	public void SendGpuCommands() { }

	public void Unregister(GeometryPoolHandle handle) { }

	private void UpdateGeoGpuState(Mesh mesh, GeometryPoolHandle handle) { }

}

