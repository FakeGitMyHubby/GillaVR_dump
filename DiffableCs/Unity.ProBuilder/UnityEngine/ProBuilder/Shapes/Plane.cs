namespace UnityEngine.ProBuilder.Shapes;

public class Plane : Shape
{
	private int m_HeightSegments; //Field offset: 0x10
	private int m_WidthSegments; //Field offset: 0x14

	public Plane() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

}

