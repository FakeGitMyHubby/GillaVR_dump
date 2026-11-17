namespace UnityEngine.UIElements;

public class Painter2D : T2
{
	[Flags]
	internal enum MeshFlags : int
	{
		None = null,
		SkipDynamicAtlas = null,
		IsUsingVectorImageGradients = null,
		SliceTiled = null,
	}

	private struct Painter2DJobData
	{
		public UnsafeMeshGenerationNode node; //Field offset: 0x0
		public int snapshotIndex; //Field offset: 0x8
		public nint vectorImagePtr; //Field offset: 0x10
		public nint texturePtr; //Field offset: 0x18

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <isPainterActive>k__BackingField; //Field offset: 0x10
	private static readonly ProfilerMarker s_StrokeMarker; //Field offset: 0x18
	private static readonly ProfilerMarker s_FillMarker; //Field offset: 0x20
	private static readonly ProfilerMarker s_ClipMarker; //Field offset: 0x28
	private MeshGenerationContext m_Ctx; //Field offset: 0x10
	internal DetachedAllocator m_DetachedAllocator; //Field offset: 0x18
	internal SafeHandleAccess m_Handle; //Field offset: 0x20
	private FillGradient m_CachedFillGradient; //Field offset: 0x28
	private Texture2D m_CachedFillTexture; //Field offset: 0x60
	private FillGradient m_CachedStrokeFillGradient; //Field offset: 0x68
	private List<float> m_CachedDashPattern; //Field offset: 0xA0
	private List<Painter2DJobData> m_JobSnapshots; //Field offset: 0xA8
	private List<VectorImage> m_VectorImageToRelease; //Field offset: 0xB0
	private NativeArray<Painter2DJobData> m_JobParameters; //Field offset: 0xB8
	private bool m_Disposed; //Field offset: 0xC8
	private MeshGenerationCallback m_OnMeshGenerationDelegate; //Field offset: 0xD0

	internal static bool isPainterActive
	{
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static Painter2D() { }

	internal Painter2D(MeshGenerationContext ctx) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	private void OnMeshGeneration(MeshGenerationContext ctx, object data) { }

	internal void Reset() { }

	internal void ScheduleJobs(MeshGenerationContext mgc) { }

	[CompilerGenerated]
	internal static void set_isPainterActive(bool value) { }

}

