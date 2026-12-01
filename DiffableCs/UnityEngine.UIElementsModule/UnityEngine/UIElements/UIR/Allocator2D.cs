namespace UnityEngine.UIElements.UIR;

internal class Allocator2D
{
	public class Area
	{
		public RectInt rect; //Field offset: 0x10
		public BestFitAllocator allocator; //Field offset: 0x20

		public Area(RectInt rect) { }

	}

	public class GPUBuffer`1 : IEnumerator<KeyValue<TKey, TValue>>
	{
		private nint buffer; //Field offset: 0x0
		private int elemCount; //Field offset: 0x0
		private int elemStride; //Field offset: 0x0

		internal nint BufferPointer
		{
			 get { } //Length: 8
		}

		public int ElementStride
		{
			 get { } //Length: 8
		}

		public GPUBuffer`1(int elementCount, GpuBufferFlags bufferFlags) { }

		public void Dispose() { }

		internal nint get_BufferPointer() { }

		public int get_ElementStride() { }

		public void UpdateRanges(NativeSlice<GfxUpdateBufferRange> ranges, int writeStart, int writeEnd) { }

	}

	public class Row
	{
		public static readonly LinkedPool<Row> pool; //Field offset: 0x0
		public RectInt rect; //Field offset: 0x18
		public Area area; //Field offset: 0x28
		public BestFitAllocator allocator; //Field offset: 0x30
		public Alloc alloc; //Field offset: 0x38
		public Row next; //Field offset: 0x50

		private static Row() { }

		public Row() { }

		private static Row Create() { }

		private static void Reset(Row row) { }

	}

	private readonly Vector2Int m_MinSize; //Field offset: 0x10
	private readonly Vector2Int m_MaxSize; //Field offset: 0x18
	private readonly Vector2Int m_MaxAllocSize; //Field offset: 0x20
	private readonly int m_RowHeightBias; //Field offset: 0x28
	private readonly Row[] m_Rows; //Field offset: 0x30
	private readonly List<Area> m_Areas; //Field offset: 0x38

	public Allocator2D(Vector2Int minSize, Vector2Int maxSize, int rowHeightBias) { }

	private static void BuildAreas(List<Area> areas, Vector2Int minSize, Vector2Int maxSize) { }

	private static Row[] BuildRowArray(int maxRowHeight, int rowHeightBias) { }

	private static Vector2Int ComputeMaxAllocSize(List<Area> areas, int rowHeightBias) { }

	public void Free(Alloc2D alloc2D) { }

	public bool TryAllocate(int width, int height, out Alloc2D alloc2D) { }

}

