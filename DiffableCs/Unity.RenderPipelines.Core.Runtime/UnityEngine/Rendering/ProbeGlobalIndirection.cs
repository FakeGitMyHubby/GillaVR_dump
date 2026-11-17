namespace UnityEngine.Rendering;

internal class ProbeGlobalIndirection
{
	public struct DataLocation
	{
		internal Texture TexL0_L1rx; //Field offset: 0x0
		internal Texture TexL1_G_ry; //Field offset: 0x8
		internal Texture TexL1_B_rz; //Field offset: 0x10
		internal Texture TexL2_0; //Field offset: 0x18
		internal Texture TexL2_1; //Field offset: 0x20
		internal Texture TexL2_2; //Field offset: 0x28
		internal Texture TexL2_3; //Field offset: 0x30
		internal Texture TexProbeOcclusion; //Field offset: 0x38
		internal Texture TexValidity; //Field offset: 0x40
		internal Texture TexSkyOcclusion; //Field offset: 0x48
		internal Texture TexSkyShadingDirectionIndices; //Field offset: 0x50
		internal int width; //Field offset: 0x58
		internal int height; //Field offset: 0x5C
		internal int depth; //Field offset: 0x60

		internal void Cleanup() { }

	}

	private const int kUintPerEntry = null; //Field offset: 0x0
	internal const int kEntryMaxSubdivLevel = null; //Field offset: 0x0
	[CompilerGenerated]
	private int <estimatedVMemCost>k__BackingField; //Field offset: 0x10
	private ComputeBuffer m_IndexOfIndicesBuffer; //Field offset: 0x18
	private uint[] m_IndexOfIndicesData; //Field offset: 0x20
	private int m_CellSizeInMinBricks; //Field offset: 0x28
	private Vector3Int m_EntriesCount; //Field offset: 0x2C
	private Vector3Int m_EntryMin; //Field offset: 0x38
	private Vector3Int m_EntryMax; //Field offset: 0x44
	private bool m_NeedUpdateComputeBuffer; //Field offset: 0x50

	internal int entriesPerCellDimension
	{
		 get { } //Length: 32
	}

	private int entrySizeInBricks
	{
		 get { } //Length: 20
	}

	internal int estimatedVMemCost
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal ProbeGlobalIndirection(Vector3Int cellMin, Vector3Int cellMax, int cellSizeInMinBricks) { }

	internal void Cleanup() { }

	internal int get_entriesPerCellDimension() { }

	private int get_entrySizeInBricks() { }

	[CompilerGenerated]
	internal int get_estimatedVMemCost() { }

	internal int GetFlatIdxForEntry(Vector3Int entryPosition) { }

	private int GetFlatIndex(Vector3Int normalizedPos) { }

	internal int[] GetFlatIndicesForCell(Vector3Int cellPosition) { }

	internal Vector3Int GetGlobalIndirectionDimension() { }

	internal Vector3Int GetGlobalIndirectionMinEntry() { }

	internal void GetMinMaxEntry(out Vector3Int minEntry, out Vector3Int maxEntry) { }

	internal void GetRuntimeResources(ref RuntimeResources rr) { }

	internal void MarkEntriesAsUnloaded(int[] entriesFlatIndices) { }

	internal void PushComputeData() { }

	[CompilerGenerated]
	private void set_estimatedVMemCost(int value) { }

	internal void UpdateCell(CellIndexInfo cellInfo) { }

}

