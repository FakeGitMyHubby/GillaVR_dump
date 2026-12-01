namespace UnityEngine.ProBuilder.Shapes;

public class Door : Shape
{
	private float m_DoorHeight; //Field offset: 0x10
	private float m_LegWidth; //Field offset: 0x14

	public Door() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

}

