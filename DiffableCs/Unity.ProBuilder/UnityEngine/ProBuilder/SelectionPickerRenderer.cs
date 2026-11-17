namespace UnityEngine.ProBuilder;

internal static class SelectionPickerRenderer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<SimpleTuple<float, Vector2>> <>9__6_0; //Field offset: 0x8
		public static Func<SimpleTuple<float, Vector2>, Vector2> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <Sort>b__6_0(SimpleTuple<float, Vector2> a, SimpleTuple<float, Vector2> b) { }

		internal Vector2 <Sort>b__6_1(SimpleTuple<float, Vector2> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Face, IEnumerable<int>> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<int> <GenerateFacePickingObjects>b__24_0(Face x) { }

	}

	internal interface ISelectionPickerRenderer
	{

		public Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width, int height) { }

	}

	internal class SelectionPickerRendererHDRP : T
	{

		public SelectionPickerRendererHDRP() { }

		public Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width = null, int height = null) { }

	}

	internal class SelectionPickerRendererStandard : IComparable<TValueType>
	{

		public SelectionPickerRendererStandard() { }

		public Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width = null, int height = null) { }

	}

	internal class SelectionPickerRendererURP : T
	{
		private static Camera m_LastCamera; //Field offset: 0x0

		public SelectionPickerRendererURP() { }

		private static void CustomRenderPass(ScriptableRenderContext ctx, Camera camera) { }

		public Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width = null, int height = null) { }

	}

	private const string k_FacePickerOcclusionTintUniform = null; //Field offset: 0x0
	private static readonly Color k_Blackf; //Field offset: 0x0
	private const uint k_PickerHashNone = null; //Field offset: 0x0
	private const uint k_PickerHashMin = null; //Field offset: 0x0
	private const uint k_PickerHashMax = null; //Field offset: 0x0
	private const uint k_MinEdgePixelsForValidSelection = null; //Field offset: 0x0
	private static readonly Color k_Whitef; //Field offset: 0x10
	private static bool s_Initialized; //Field offset: 0x20
	private static ISelectionPickerRenderer s_PickerRenderer; //Field offset: 0x28
	private static RenderTextureFormat s_RenderTextureFormat; //Field offset: 0x30
	private static readonly RenderTextureFormat[] s_PreferredFormats; //Field offset: 0x38

	private static ISelectionPickerRenderer pickerRenderer
	{
		 get { } //Length: 248
	}

	private static RenderTextureFormat renderTextureFormat
	{
		 get { } //Length: 328
	}

	private static TextureFormat textureFormat
	{
		 get { } //Length: 8
	}

	private static SelectionPickerRenderer() { }

	private static Mesh BuildEdgeMesh(ProBuilderMesh pb, Dictionary<uint, SimpleTuple<ProBuilderMesh, Edge>> map, ref uint index) { }

	private static Mesh BuildVertexMesh(ProBuilderMesh pb, Dictionary<uint, SimpleTuple<ProBuilderMesh, int>> map, ref uint index) { }

	public static uint DecodeRGBA(Color32 color) { }

	public static Color32 EncodeRGBA(uint hash) { }

	private static void GenerateEdgePickingObjects(IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<uint, SimpleTuple<ProBuilderMesh, Edge>> map, out GameObject[] depthObjects, out GameObject[] pickerObjects) { }

	private static GameObject[] GenerateFacePickingObjects(IList<ProBuilderMesh> selection, out Dictionary<uint, SimpleTuple<ProBuilderMesh, Face>> map) { }

	private static void GenerateVertexPickingObjects(IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<uint, SimpleTuple<ProBuilderMesh, int>> map, out GameObject[] depthObjects, out GameObject[] pickerObjects) { }

	private static ISelectionPickerRenderer get_pickerRenderer() { }

	private static RenderTextureFormat get_renderTextureFormat() { }

	private static TextureFormat get_textureFormat() { }

	public static Dictionary<ProBuilderMesh, HashSet<Edge>> PickEdgesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, bool doDepthTest, int renderTextureWidth = null, int renderTextureHeight = null) { }

	public static Dictionary<ProBuilderMesh, HashSet<Face>> PickFacesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, int renderTextureWidth = null, int renderTextureHeight = null) { }

	public static Dictionary<ProBuilderMesh, HashSet<int>> PickVerticesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, bool doDepthTest, int renderTextureWidth = null, int renderTextureHeight = null) { }

	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<uint, SimpleTuple<ProBuilderMesh, int>> map, int width = null, int height = null) { }

	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<uint, SimpleTuple<ProBuilderMesh, Edge>> map, int width = null, int height = null) { }

	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, out Dictionary<uint, SimpleTuple<ProBuilderMesh, Face>> map, int width = null, int height = null) { }

	private static bool ShouldUseHDRP() { }

	private static bool ShouldUseURP() { }

}

