namespace UnityEngine.ProBuilder;

public sealed class PolyShape : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Dictionary<Vertex, int>, IEnumerable<Vertex>> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Vertex> <CollapseSharedVertices>b__11_0(Dictionary<Vertex, int> x) { }

	}

	private const string k_HelpUrl = null; //Field offset: 0x0
	private const string k_IconPath = null; //Field offset: 0x0
	private ProBuilderMesh m_Mesh; //Field offset: 0x20
	internal List<Vector3> m_Points; //Field offset: 0x28
	private float m_Extrude; //Field offset: 0x30
	private PolyEditMode m_EditMode; //Field offset: 0x34
	private bool m_FlipNormals; //Field offset: 0x38
	internal bool isOnGrid; //Field offset: 0x39

	public ReadOnlyCollection<Vector3> controlPoints
	{
		 get { } //Length: 124
	}

	public float extrude
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool flipNormals
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ProBuilderMesh mesh
	{
		 get { } //Length: 160
		 set { } //Length: 8
	}

	internal PolyEditMode polyEditMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PolyShape() { }

	public ReadOnlyCollection<Vector3> get_controlPoints() { }

	public float get_extrude() { }

	public bool get_flipNormals() { }

	internal ProBuilderMesh get_mesh() { }

	internal PolyEditMode get_polyEditMode() { }

	private bool IsSnapEnabled() { }

	public void set_extrude(float value) { }

	public void set_flipNormals(bool value) { }

	internal void set_mesh(ProBuilderMesh value) { }

	internal void set_polyEditMode(PolyEditMode value) { }

	public void SetControlPoints(IList<Vector3> points) { }

}

