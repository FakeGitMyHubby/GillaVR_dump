namespace UnityEngine.UIElements;

internal class ATGTextJobSystem
{
	private struct ConvertToUIRVertexJobData : IEnumerator<TElement>
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		public TempMeshAllocator alloc; //Field offset: 0x8

		public void Execute(int index) { }

	}

	private struct GenerateTextJobData : T
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		public TempMeshAllocator alloc; //Field offset: 0x8

		public void Execute(int index) { }

	}

	private class ManagedJobData
	{
		public TextElement textElement; //Field offset: 0x10
		public MeshGenerationNode node; //Field offset: 0x18
		public NativeTextInfo textInfo; //Field offset: 0x20
		public bool success; //Field offset: 0x38
		public List<Texture2D> atlases; //Field offset: 0x40
		public List<float> sdfScales; //Field offset: 0x48
		public List<NativeSlice<Vertex>> vertices; //Field offset: 0x50
		public List<NativeSlice<ushort>> indices; //Field offset: 0x58
		public List<GlyphRenderMode> renderModes; //Field offset: 0x60
		public List<List<List<int>>> textElementIndicesByMesh; //Field offset: 0x68
		public List<bool> hasMultipleColorsByMesh; //Field offset: 0x70
		public Dictionary<EntityId, HashSet<uint>> missingGlyphsPerFontAsset; //Field offset: 0x78
		public bool hasMissingGlyphs; //Field offset: 0x80

		public ManagedJobData() { }

		public void Clear() { }

	}

	private struct PrepareShapingJob : IEnumerator<T>
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0

		public void Execute(int index) { }

	}

	private struct ResolveContext
	{
		public StyleSheet sheet; //Field offset: 0x0
		public StyleValueHandle[] handles; //Field offset: 0x8

	}

	private static readonly ObjectPool<ManagedJobData> s_JobDataPool; //Field offset: 0x0
	private static ObjectPool<Dictionary<EntityId, HashSet<uint>>> s_AggregatedMissingGlyphsPool; //Field offset: 0x8
	private static readonly ProfilerMarker k_GenerateTextMarker; //Field offset: 0x10
	private static readonly ProfilerMarker k_ATGTextJobMarker; //Field offset: 0x18
	private static readonly ProfilerMarker k_PrepareShapingMarker; //Field offset: 0x20
	private static readonly bool k_IsMultiThreaded; //Field offset: 0x28
	private static List<uint> s_GlyphsToAddBuffer; //Field offset: 0x30
	private GCHandle textJobDatasHandle; //Field offset: 0x10
	private List<ManagedJobData> textJobDatas; //Field offset: 0x18
	private bool hasPendingTextWork; //Field offset: 0x20
	internal MeshGenerationCallback m_GenerateTextJobifiedCallback; //Field offset: 0x28
	internal MeshGenerationCallback m_PopulateGlyphsCallback; //Field offset: 0x30
	internal MeshGenerationCallback m_AddDrawEntriesCallback; //Field offset: 0x38
	private List<TextElement> m_PrepareShapingDataList; //Field offset: 0x40

	private static ATGTextJobSystem() { }

	public ATGTextJobSystem() { }

	private void AddDrawEntries(MeshGenerationContext mgc, object _) { }

	private static void ConvertMeshInfoToUIRVertex(Span<ATGMeshInfo> meshInfos, TempMeshAllocator alloc, TextElement visualElement, List<List<List<int>>> textElementIndicesByMesh, List<bool> hasMultipleColorsByMesh, ref List<Texture2D> atlases, ref List<NativeSlice<Vertex>> verticesArray, ref List<NativeSlice<ushort>> indicesArray, ref List<GlyphRenderMode> renderModes, ref List<float> sdfScales) { }

	public void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

	private void GenerateTextJobified(MeshGenerationContext mgc, object _) { }

	private void PopulateGlyphs(MeshGenerationContext mgc, object _) { }

	internal void PrepareShapingBeforeLayout(BaseVisualElementPanel panel) { }

	private static bool PrepareTextElementForJobsOnMainThread(TextElement textElement) { }

}

