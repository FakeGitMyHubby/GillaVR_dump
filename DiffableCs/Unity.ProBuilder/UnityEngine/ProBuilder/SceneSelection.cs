namespace UnityEngine.ProBuilder;

[EditorBrowsable(1)]
public class SceneSelection : IComparable<T>
{
	public GameObject gameObject; //Field offset: 0x10
	public ProBuilderMesh mesh; //Field offset: 0x18
	private List<int> m_Vertices; //Field offset: 0x20
	private List<Edge> m_Edges; //Field offset: 0x28
	private List<Face> m_Faces; //Field offset: 0x30
	[Obsolete("Use SetSingleVertex")]
	public int vertex; //Field offset: 0x38
	[Obsolete("Use SetSingleEdge")]
	public Edge edge; //Field offset: 0x3C
	[Obsolete("Use SetSingleFace")]
	public Face face; //Field offset: 0x48

	public List<Edge> edges
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<Face> faces
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<int> vertexes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal SceneSelection(ProBuilderMesh mesh, List<Edge> edges) { }

	public SceneSelection(GameObject gameObject = null) { }

	public SceneSelection(ProBuilderMesh mesh, int vertex) { }

	public SceneSelection(ProBuilderMesh mesh, Edge edge) { }

	public SceneSelection(ProBuilderMesh mesh, Face face) { }

	internal SceneSelection(ProBuilderMesh mesh, List<int> vertexes) { }

	internal SceneSelection(ProBuilderMesh mesh, List<Face> faces) { }

	public void Clear() { }

	public void CopyTo(SceneSelection dst) { }

	public override bool Equals(object obj) { }

	public bool Equals(SceneSelection other) { }

	public List<Edge> get_edges() { }

	public List<Face> get_faces() { }

	public List<int> get_vertexes() { }

	public override int GetHashCode() { }

	public static bool op_Equality(SceneSelection left, SceneSelection right) { }

	public static bool op_Inequality(SceneSelection left, SceneSelection right) { }

	public void set_edges(List<Edge> value) { }

	public void set_faces(List<Face> value) { }

	public void set_vertexes(List<int> value) { }

	public void SetSingleEdge(Edge edge) { }

	public void SetSingleFace(Face face) { }

	public void SetSingleVertex(int vertex) { }

	public override string ToString() { }

}

