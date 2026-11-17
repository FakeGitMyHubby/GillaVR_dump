namespace UnityEngine.ProBuilder.Shapes;

public abstract class Shape
{

	protected Shape() { }

	public abstract void CopyShape(Shape shape) { }

	public abstract Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	internal abstract void SetParametersToBuiltInShape() { }

	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

