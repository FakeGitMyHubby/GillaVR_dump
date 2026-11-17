namespace UnityEngine.UIElements.UIR;

internal class GpuUpdaterMapped`1
{
	private struct MaskMesh
	{
		public NativeSlice<Vertex> vertices; //Field offset: 0x0
		public NativeSlice<ushort> indices; //Field offset: 0x10
		public int indexOffset; //Field offset: 0x20

	}

	private CircularRangeBuffer<GfxUpdateBufferRange> m_UpdateRangesPool; //Field offset: 0x0
	private int m_CurrentFrameIndex; //Field offset: 0x0
	private PerFrameData<T>[] m_FrameDataArray; //Field offset: 0x0

	public GpuUpdaterMapped`1() { }

	public override void AdvanceFrame() { }

	public override void CompleteUpdate() { }

	protected override void Dispose(bool disposing) { }

	public override void ProcessDataSet(DataSet<T> dataSet) { }

	private void UploadDirtyRanges(DataSet<T> dataSet) { }

}

