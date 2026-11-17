namespace UnityEngine.ProBuilder.Shapes;

[Shape("Sphere")]
public class Sphere : Shape
{
	private static readonly Vector3[] k_IcosphereVertices; //Field offset: 0x0
	private static readonly int[] k_IcosphereTriangles; //Field offset: 0x8
	[Range(1, 5)]
	[SerializeField]
	private int m_Subdivisions; //Field offset: 0x10
	private int m_BottomMostVertexIndex; //Field offset: 0x14
	[SerializeField]
	private bool m_Smooth; //Field offset: 0x18

	private static Sphere() { }

	public Sphere() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

	private static Vector3[] SubdivideIcosahedron(Vector3[] vertices, float radius) { }

	public override Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

