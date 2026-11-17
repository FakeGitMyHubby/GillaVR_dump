namespace UnityEngine.ProBuilder.Shapes;

[Shape("Sprite")]
public class Sprite : Shape
{

	public Sprite() { }

	public override void CopyShape(Shape shape) { }

	public override Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal override void SetParametersToBuiltInShape() { }

}

