namespace UnityEngine.ProBuilder.Shapes;

public class Arch : Shape
{
	private float m_Thickness; //Field offset: 0x10
	private int m_NumberOfSides; //Field offset: 0x14
	private float m_ArchDegrees; //Field offset: 0x18
	private bool m_EndCaps; //Field offset: 0x1C
	private bool m_Smooth; //Field offset: 0x1D

	public Arch() { }

	public override void CopyShape(Shape shape) { }

	private Vector3[] GetFace(Vector2 vertex1, Vector2 vertex2, float depth) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

}

