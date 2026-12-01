namespace UnityEngine.ProBuilder.Shapes;

public class Cone : Shape
{
	internal int m_NumberOfSides; //Field offset: 0x10
	private float m_Radius; //Field offset: 0x14
	private bool m_Smooth; //Field offset: 0x18

	public Cone() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

	public override Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

