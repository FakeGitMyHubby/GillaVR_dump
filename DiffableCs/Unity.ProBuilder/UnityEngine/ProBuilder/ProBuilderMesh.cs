namespace UnityEngine.ProBuilder;

[AddComponentMenu("//ProBuilder MeshFilter")]
[DisallowMultipleComponent]
[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[ExecuteInEditMode]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[RequireComponent(typeof(MeshRenderer))]
public sealed class ProBuilderMesh : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vector4, Vector2> <>9__120_0; //Field offset: 0x8
		public static Func<Vector4, Vector2> <>9__120_1; //Field offset: 0x10
		public static Func<Face, int> <>9__128_0; //Field offset: 0x18
		public static Func<Face, int> <>9__130_0; //Field offset: 0x20
		public static Func<Face, Face> <>9__173_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal Face <CopyFrom>b__173_0(Face x) { }

		internal int <get_indexCount>b__128_0(Face x) { }

		internal int <get_triangleCount>b__130_0(Face x) { }

		internal Vector2 <SetUVs>b__120_0(Vector4 x) { }

		internal Vector2 <SetUVs>b__120_1(Vector4 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass176_0
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass176_0() { }

		internal bool <GetUnusedTextureGroup>b__0(Face element) { }

	}

	[Flags]
	private enum CacheValidState : byte
	{
		SharedVertex = null,
		SharedTexture = null,
	}

	internal struct NonVersionedEditScope : IComparable<TKey>
	{
		private readonly ProBuilderMesh m_Mesh; //Field offset: 0x0
		private readonly ushort m_VersionIndex; //Field offset: 0x8

		public NonVersionedEditScope(ProBuilderMesh mesh) { }

		public void Dispose() { }

	}

	internal enum PolyEditMode : int
	{
		None = null,
		Path = null,
		Height = null,
		Edit = null,
	}

	internal const HideFlags k_MeshFilterHideFlags = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<ProBuilderMesh> meshWillBeDestroyed; //Field offset: 0x0
	public const uint maxVertexCount = null; //Field offset: 0x0
	internal const int k_MeshFormatVersionAutoUVScaleOffset = null; //Field offset: 0x0
	internal const int k_MeshFormatVersionSubmeshMaterialRefactor = null; //Field offset: 0x0
	internal const ushort k_UnitializedVersionIndex = null; //Field offset: 0x0
	private const int k_UVChannelCount = null; //Field offset: 0x0
	private const string k_IconPath = null; //Field offset: 0x0
	private const string k_HelpUrl = null; //Field offset: 0x0
	internal const int k_MeshFormatVersion = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<ProBuilderMesh> meshWasInitialized; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<ProBuilderMesh> componentWillBeDestroyed; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<ProBuilderMesh> componentHasBeenReset; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<ProBuilderMesh> elementSelectionChanged; //Field offset: 0x20
	private static HashSet<int> s_CachedHashSet; //Field offset: 0x28
	[SerializeField]
	private int m_MeshFormatVersion; //Field offset: 0x20
	[FormerlySerializedAs("_quads")]
	[SerializeField]
	private Face[] m_Faces; //Field offset: 0x28
	[FormerlySerializedAs("_sharedIndices")]
	[FormerlySerializedAs("m_SharedVertexes")]
	[SerializeField]
	private SharedVertex[] m_SharedVertices; //Field offset: 0x30
	private CacheValidState m_CacheValid; //Field offset: 0x38
	private Dictionary<int, int> m_SharedVertexLookup; //Field offset: 0x40
	[FormerlySerializedAs("_sharedIndicesUV")]
	[SerializeField]
	private SharedVertex[] m_SharedTextures; //Field offset: 0x48
	private Dictionary<int, int> m_SharedTextureLookup; //Field offset: 0x50
	[FormerlySerializedAs("_vertices")]
	[SerializeField]
	private Vector3[] m_Positions; //Field offset: 0x58
	[FormerlySerializedAs("_uv")]
	[SerializeField]
	private Vector2[] m_Textures0; //Field offset: 0x60
	[FormerlySerializedAs("_uv3")]
	[SerializeField]
	private List<Vector4> m_Textures2; //Field offset: 0x68
	[FormerlySerializedAs("_uv4")]
	[SerializeField]
	private List<Vector4> m_Textures3; //Field offset: 0x70
	[FormerlySerializedAs("_tangents")]
	[SerializeField]
	private Vector4[] m_Tangents; //Field offset: 0x78
	private Vector3[] m_Normals; //Field offset: 0x80
	[FormerlySerializedAs("_colors")]
	[SerializeField]
	private Color[] m_Colors; //Field offset: 0x88
	[CompilerGenerated]
	private bool <userCollisions>k__BackingField; //Field offset: 0x90
	[FormerlySerializedAs("unwrapParameters")]
	[SerializeField]
	private UnwrapParameters m_UnwrapParameters; //Field offset: 0x98
	[FormerlySerializedAs("dontDestroyMeshOnDelete")]
	[SerializeField]
	private bool m_PreserveMeshAssetOnDestroy; //Field offset: 0xA0
	[SerializeField]
	internal string assetGuid; //Field offset: 0xA8
	[SerializeField]
	private Mesh m_Mesh; //Field offset: 0xB0
	private MeshRenderer m_MeshRenderer; //Field offset: 0xB8
	private MeshFilter m_MeshFilter; //Field offset: 0xC0
	[SerializeField]
	private ushort m_VersionIndex; //Field offset: 0xC8
	private ushort m_InstanceVersionIndex; //Field offset: 0xCA
	[SerializeField]
	private bool m_IsSelectable; //Field offset: 0xCC
	[SerializeField]
	private int[] m_SelectedFaces; //Field offset: 0xD0
	[SerializeField]
	private Edge[] m_SelectedEdges; //Field offset: 0xD8
	[SerializeField]
	private int[] m_SelectedVertices; //Field offset: 0xE0
	private bool m_SelectedCacheDirty; //Field offset: 0xE8
	private int m_SelectedSharedVerticesCount; //Field offset: 0xEC
	private int m_SelectedCoincidentVertexCount; //Field offset: 0xF0
	private HashSet<int> m_SelectedSharedVertices; //Field offset: 0xF8
	private List<int> m_SelectedCoincidentVertices; //Field offset: 0x100

	internal static event Action<ProBuilderMesh> componentHasBeenReset
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	internal static event Action<ProBuilderMesh> componentWillBeDestroyed
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<ProBuilderMesh> elementSelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	internal static event Action<ProBuilderMesh> meshWasInitialized
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action<ProBuilderMesh> meshWillBeDestroyed
	{
		[CompilerGenerated]
		 add { } //Length: 240
		[CompilerGenerated]
		 remove { } //Length: 240
	}

	public IList<Color> colors
	{
		 get { } //Length: 128
		 set { } //Length: 424
	}

	internal Color[] colorsInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int edgeCount
	{
		 get { } //Length: 144
	}

	public int faceCount
	{
		 get { } //Length: 24
	}

	public IList<Face> faces
	{
		 get { } //Length: 124
		 set { } //Length: 168
	}

	internal Face[] facesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal MeshFilter filter
	{
		 get { } //Length: 176
	}

	[Obsolete("InstanceID is not used to track mesh references as of 2023/04/12")]
	internal int id
	{
		 get { } //Length: 32
	}

	public int indexCount
	{
		 get { } //Length: 276
	}

	internal Mesh mesh
	{
		 get { } //Length: 212
		 set { } //Length: 8
	}

	internal int meshFormatVersion
	{
		 get { } //Length: 8
	}

	public MeshSyncState meshSyncState
	{
		 get { } //Length: 188
	}

	internal ushort nonSerializedVersionIndex
	{
		 get { } //Length: 8
	}

	public IList<Vector3> normals
	{
		 get { } //Length: 128
	}

	internal Vector3[] normalsInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<Vector3> positions
	{
		 get { } //Length: 124
		 set { } //Length: 168
	}

	internal Vector3[] positionsInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool preserveMeshAssetOnDestroy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal MeshRenderer renderer
	{
		 get { } //Length: 112
	}

	public bool selectable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int selectedCoincidentVertexCount
	{
		 get { } //Length: 24
	}

	internal IEnumerable<int> selectedCoincidentVertices
	{
		 get { } //Length: 24
	}

	public int selectedEdgeCount
	{
		 get { } //Length: 24
	}

	public ReadOnlyCollection<Edge> selectedEdges
	{
		 get { } //Length: 124
	}

	internal Edge[] selectedEdgesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int selectedFaceCount
	{
		 get { } //Length: 24
	}

	public ReadOnlyCollection<int> selectedFaceIndexes
	{
		 get { } //Length: 124
	}

	internal int[] selectedFaceIndicesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Face[] selectedFacesInternal
	{
		 get { } //Length: 4
		 set { } //Length: 208
	}

	internal int[] selectedIndexesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IEnumerable<int> selectedSharedVertices
	{
		 get { } //Length: 24
	}

	internal int selectedSharedVerticesCount
	{
		 get { } //Length: 24
	}

	public int selectedVertexCount
	{
		 get { } //Length: 24
	}

	public ReadOnlyCollection<int> selectedVertices
	{
		 get { } //Length: 124
	}

	internal Dictionary<int, int> sharedTextureLookup
	{
		 get { } //Length: 168
	}

	internal SharedVertex[] sharedTextures
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	internal Dictionary<int, int> sharedVertexLookup
	{
		 get { } //Length: 172
	}

	public IList<SharedVertex> sharedVertices
	{
		 get { } //Length: 124
		 set { } //Length: 564
	}

	internal SharedVertex[] sharedVerticesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public IList<Vector4> tangents
	{
		 get { } //Length: 152
		 set { } //Length: 332
	}

	internal Vector4[] tangentsInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<Vector2> textures
	{
		 get { } //Length: 128
		 set { } //Length: 312
	}

	internal List<Vector4> textures2Internal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal List<Vector4> textures3Internal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Vector2[] texturesInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int triangleCount
	{
		 get { } //Length: 292
	}

	public UnwrapParameters unwrapParameters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool userCollisions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal ushort versionIndex
	{
		 get { } //Length: 8
	}

	public int vertexCount
	{
		 get { } //Length: 24
	}

	private static ProBuilderMesh() { }

	public ProBuilderMesh() { }

	[CompilerGenerated]
	private int <set_selectedFacesInternal>b__233_0(Face x) { }

	[CompilerGenerated]
	private int <SetSelectedFaces>b__247_0(Face x) { }

	[CompilerGenerated]
	private IEnumerable<int> <SetSelectedFaces>b__248_0(int x) { }

	[CompilerGenerated]
	private IEnumerable<Edge> <SetSelectedFaces>b__248_1(int x) { }

	[CompilerGenerated]
	internal static void add_componentHasBeenReset(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	internal static void add_componentWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	public static void add_elementSelectionChanged(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	internal static void add_meshWasInitialized(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	public static void add_meshWillBeDestroyed(Action<ProBuilderMesh> value) { }

	internal void AddSharedVertex(SharedVertex vertex) { }

	internal void AddToFaceSelection(int index) { }

	internal void AddToSharedVertex(int sharedVertexHandle, int vertex) { }

	private void Awake() { }

	private void CacheSelection() { }

	public void Clear() { }

	public void ClearSelection() { }

	public void CopyFrom(ProBuilderMesh other) { }

	public static ProBuilderMesh Create() { }

	public static ProBuilderMesh Create(IEnumerable<Vector3> positions, IEnumerable<Face> faces) { }

	public static ProBuilderMesh Create(IList<Vertex> vertices, IList<Face> faces, IList<SharedVertex> sharedVertices = null, IList<SharedVertex> sharedTextures = null, IList<Material> materials = null) { }

	internal static ProBuilderMesh CreateInstanceWithPoints(Vector3[] positions) { }

	internal void DestroyUnityMesh() { }

	internal void EnsureMeshColliderIsAssigned() { }

	internal void EnsureMeshFilterIsAssigned() { }

	private void FinalizeToMesh(bool usedInParticleSystem) { }

	internal void GeometryWithPoints(Vector3[] points) { }

	public IList<Color> get_colors() { }

	internal Color[] get_colorsInternal() { }

	public int get_edgeCount() { }

	public int get_faceCount() { }

	public IList<Face> get_faces() { }

	internal Face[] get_facesInternal() { }

	internal MeshFilter get_filter() { }

	internal int get_id() { }

	public int get_indexCount() { }

	internal Mesh get_mesh() { }

	internal int get_meshFormatVersion() { }

	public MeshSyncState get_meshSyncState() { }

	internal ushort get_nonSerializedVersionIndex() { }

	public IList<Vector3> get_normals() { }

	internal Vector3[] get_normalsInternal() { }

	public IList<Vector3> get_positions() { }

	internal Vector3[] get_positionsInternal() { }

	public bool get_preserveMeshAssetOnDestroy() { }

	internal MeshRenderer get_renderer() { }

	public bool get_selectable() { }

	internal int get_selectedCoincidentVertexCount() { }

	internal IEnumerable<int> get_selectedCoincidentVertices() { }

	public int get_selectedEdgeCount() { }

	public ReadOnlyCollection<Edge> get_selectedEdges() { }

	internal Edge[] get_selectedEdgesInternal() { }

	public int get_selectedFaceCount() { }

	public ReadOnlyCollection<int> get_selectedFaceIndexes() { }

	internal int[] get_selectedFaceIndicesInternal() { }

	internal Face[] get_selectedFacesInternal() { }

	internal int[] get_selectedIndexesInternal() { }

	internal IEnumerable<int> get_selectedSharedVertices() { }

	internal int get_selectedSharedVerticesCount() { }

	public int get_selectedVertexCount() { }

	public ReadOnlyCollection<int> get_selectedVertices() { }

	internal Dictionary<int, int> get_sharedTextureLookup() { }

	internal SharedVertex[] get_sharedTextures() { }

	internal Dictionary<int, int> get_sharedVertexLookup() { }

	public IList<SharedVertex> get_sharedVertices() { }

	internal SharedVertex[] get_sharedVerticesInternal() { }

	public IList<Vector4> get_tangents() { }

	internal Vector4[] get_tangentsInternal() { }

	public IList<Vector2> get_textures() { }

	internal List<Vector4> get_textures2Internal() { }

	internal List<Vector4> get_textures3Internal() { }

	internal Vector2[] get_texturesInternal() { }

	public int get_triangleCount() { }

	public UnwrapParameters get_unwrapParameters() { }

	[CompilerGenerated]
	public bool get_userCollisions() { }

	internal ushort get_versionIndex() { }

	public int get_vertexCount() { }

	internal Edge GetActiveEdge() { }

	internal Face GetActiveFace() { }

	internal int GetActiveVertex() { }

	public List<int> GetCoincidentVertices(IEnumerable<int> vertices) { }

	public void GetCoincidentVertices(IEnumerable<Face> faces, List<int> coincident) { }

	public void GetCoincidentVertices(IEnumerable<Edge> edges, List<int> coincident) { }

	public void GetCoincidentVertices(IEnumerable<int> vertices, List<int> coincident) { }

	public void GetCoincidentVertices(int vertex, List<int> coincident) { }

	public Color[] GetColors() { }

	public Vector3[] GetNormals() { }

	public Face[] GetSelectedFaces() { }

	internal int GetSharedVertexHandle(int vertex) { }

	internal HashSet<int> GetSharedVertexHandles(IEnumerable<int> vertices) { }

	public Vector4[] GetTangents() { }

	internal int GetUnusedTextureGroup(int i = null) { }

	internal ReadOnlyCollection<Vector2> GetUVs(int channel) { }

	public void GetUVs(int channel, List<Vector4> uvs) { }

	public Vertex[] GetVertices(IList<int> indexes = null) { }

	internal void GetVerticesInList(IList<Vertex> vertices) { }

	public bool HasArrays(MeshArrays channels) { }

	private void IncrementVersionIndex() { }

	internal void InvalidateCaches() { }

	internal void InvalidateFaces() { }

	internal void InvalidateSharedTextureLookup() { }

	internal void InvalidateSharedVertexLookup() { }

	private static bool IsValidTextureGroup(int group) { }

	public void MakeUnique() { }

	private void OnDestroy() { }

	internal void Rebuild() { }

	public void RebuildWithPositionsAndFaces(IEnumerable<Vector3> vertices, IEnumerable<Face> faces) { }

	public void Refresh(RefreshMask mask = null) { }

	private void RefreshColors() { }

	private void RefreshNormals() { }

	private void RefreshTangents() { }

	public void RefreshUV(IEnumerable<Face> facesToRefresh) { }

	[CompilerGenerated]
	internal static void remove_componentHasBeenReset(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	internal static void remove_componentWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	public static void remove_elementSelectionChanged(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	internal static void remove_meshWasInitialized(Action<ProBuilderMesh> value) { }

	[CompilerGenerated]
	public static void remove_meshWillBeDestroyed(Action<ProBuilderMesh> value) { }

	internal void RemoveFromFaceSelectionAtIndex(int index) { }

	private void Reset() { }

	public void set_colors(IList<Color> value) { }

	internal void set_colorsInternal(Color[] value) { }

	public void set_faces(IList<Face> value) { }

	internal void set_facesInternal(Face[] value) { }

	internal void set_mesh(Mesh value) { }

	internal void set_normalsInternal(Vector3[] value) { }

	public void set_positions(IList<Vector3> value) { }

	internal void set_positionsInternal(Vector3[] value) { }

	public void set_preserveMeshAssetOnDestroy(bool value) { }

	public void set_selectable(bool value) { }

	internal void set_selectedEdgesInternal(Edge[] value) { }

	internal void set_selectedFaceIndicesInternal(int[] value) { }

	internal void set_selectedFacesInternal(Face[] value) { }

	internal void set_selectedIndexesInternal(int[] value) { }

	internal void set_sharedTextures(SharedVertex[] value) { }

	public void set_sharedVertices(IList<SharedVertex> value) { }

	internal void set_sharedVerticesInternal(SharedVertex[] value) { }

	public void set_tangents(IList<Vector4> value) { }

	internal void set_tangentsInternal(Vector4[] value) { }

	public void set_textures(IList<Vector2> value) { }

	internal void set_textures2Internal(List<Vector4> value) { }

	internal void set_textures3Internal(List<Vector4> value) { }

	internal void set_texturesInternal(Vector2[] value) { }

	public void set_unwrapParameters(UnwrapParameters value) { }

	[CompilerGenerated]
	public void set_userCollisions(bool value) { }

	public void SetFaceColor(Face face, Color color) { }

	internal void SetGroupUV(AutoUnwrapSettings settings, int group) { }

	public void SetMaterial(IEnumerable<Face> faces, Material material) { }

	public void SetSelectedEdges(IEnumerable<Edge> edges) { }

	public void SetSelectedFaces(IEnumerable<Face> selected) { }

	internal void SetSelectedFaces(IEnumerable<int> selected) { }

	public void SetSelectedVertices(IEnumerable<int> vertices) { }

	internal void SetSharedTextures(IEnumerable<KeyValuePair<int, int>> indexes) { }

	internal void SetSharedVertices(IEnumerable<KeyValuePair<int, int>> indexes) { }

	internal void SetTexturesCoincident(IEnumerable<int> vertices) { }

	public void SetUVs(int channel, List<Vector4> uvs) { }

	public void SetVertices(IList<Vertex> vertices, bool applyMesh = null) { }

	public void SetVerticesCoincident(IEnumerable<int> vertices) { }

	public void ToMesh(MeshTopology preferredTopology = null) { }

	internal int UnusedElementGroup(int i = null) { }

}

