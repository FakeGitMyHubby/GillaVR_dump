namespace UnityEngine.Rendering;

internal class MeshGizmo : T9
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Dictionary<int, bool> <.cctor>b__4_0() { }

	}

	public static readonly int vertexCountPerCube; //Field offset: 0x0
	public Mesh mesh; //Field offset: 0x10
	private List<Vector3> vertices; //Field offset: 0x18
	private List<int> indices; //Field offset: 0x20
	private List<Color> colors; //Field offset: 0x28
	private Material wireMaterial; //Field offset: 0x30
	private Material dottedWireMaterial; //Field offset: 0x38
	private Material solidMaterial; //Field offset: 0x40

	private static MeshGizmo() { }

	public MeshGizmo(int capacity = null) { }

	[CompilerGenerated]
	private void <AddWireCube>g__AddEdge|10_0(Vector3 p1, Vector3 p2, ref <>c__DisplayClass10_0 unnamed_param_2) { }

	public void AddWireCube(Vector3 center, Vector3 size, Color color) { }

	public void Clear() { }

	public void Dispose() { }

	private void DrawMesh(Matrix4x4 trs, Material mat, MeshTopology topology, CompareFunction depthTest, string gizmoName) { }

	public void RenderWireframe(Matrix4x4 trs, CompareFunction depthTest = null, string gizmoName = null) { }

}

