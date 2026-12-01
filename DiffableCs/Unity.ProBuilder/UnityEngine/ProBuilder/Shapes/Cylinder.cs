namespace UnityEngine.ProBuilder.Shapes;

public class Cylinder : Shape
{
	private int m_AxisDivisions; //Field offset: 0x10
	private int m_HeightCuts; //Field offset: 0x14
	private bool m_Smooth; //Field offset: 0x18

	public Cylinder() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

	public override Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

