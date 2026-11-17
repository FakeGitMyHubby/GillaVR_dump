namespace UnityEngine.UIElements;

internal class UITKTextJobSystem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass139_0
	{
		public EventBase evt; //Field offset: 0x10
		public TextElement <>4__this; //Field offset: 0x18
		public long evtTimestamp; //Field offset: 0x20

		public <>c__DisplayClass139_0() { }

		internal void <EditionHandleEvent>b__0(FocusEvent _) { }

	}

	private struct GenerateTextJobData : T
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		[ReadOnly]
		public TempMeshAllocator alloc; //Field offset: 0x8

		public void Execute(int index) { }

	}

	private class ManagedJobData
	{
		public TextElement visualElement; //Field offset: 0x10
		public MeshGenerationNode node; //Field offset: 0x18
		public List<Material> materials; //Field offset: 0x20
		public List<GlyphRenderMode> renderModes; //Field offset: 0x28
		public List<NativeSlice<Vertex>> vertices; //Field offset: 0x30
		public List<NativeSlice<ushort>> indices; //Field offset: 0x38
		public bool prepareSuccess; //Field offset: 0x40

		public ManagedJobData() { }

		public void Release() { }

	}

	private struct PrepareTextJobData : TPriority
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0

		public void Execute(int index) { }

	}

	private static readonly ProfilerMarker k_ExecuteMarker; //Field offset: 0x0
	private static readonly ProfilerMarker k_UpdateMainThreadMarker; //Field offset: 0x8
	private static readonly ProfilerMarker k_PrepareMainThreadMarker; //Field offset: 0x10
	private static readonly ProfilerMarker k_PrepareJobifiedMarker; //Field offset: 0x18
	private static ObjectPool<ManagedJobData> s_JobDataPool; //Field offset: 0x20
	private static ObjectPool<List<Material>> s_MaterialsPool; //Field offset: 0x28
	private static ObjectPool<List<GlyphRenderMode>> s_RenderModesPool; //Field offset: 0x30
	private static ObjectPool<List<NativeSlice<Vertex>>> s_VerticesPool; //Field offset: 0x38
	private static ObjectPool<List<NativeSlice<ushort>>> s_IndicesPool; //Field offset: 0x40
	private GCHandle textJobDatasHandle; //Field offset: 0x10
	private List<ManagedJobData> textJobDatas; //Field offset: 0x18
	private bool hasPendingTextWork; //Field offset: 0x20
	internal MeshGenerationCallback m_PrepareTextJobifiedCallback; //Field offset: 0x28
	internal MeshGenerationCallback m_GenerateTextJobifiedCallback; //Field offset: 0x30
	internal MeshGenerationCallback m_AddDrawEntriesCallback; //Field offset: 0x38

	private static UITKTextJobSystem() { }

	public UITKTextJobSystem() { }

	private void AddDrawEntries(MeshGenerationContext mgc, object _) { }

	private static void ConvertMeshInfoToUIRVertex(MeshInfo[] meshInfos, TempMeshAllocator alloc, TextElement visualElement, ref List<Material> materials, ref List<NativeSlice<Vertex>> verticesArray, ref List<NativeSlice<ushort>> indicesArray, ref List<GlyphRenderMode> renderModes) { }

	internal void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

	private void GenerateTextJobified(MeshGenerationContext mgc, object _) { }

	private static void OnGetManagedJob(ManagedJobData managedJobData) { }

	internal void PrepareTextJobified(MeshGenerationContext mgc, object _) { }

}

