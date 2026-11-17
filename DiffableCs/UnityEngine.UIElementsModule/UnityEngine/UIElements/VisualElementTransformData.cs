namespace UnityEngine.UIElements;

internal struct VisualElementTransformData
{
	public static readonly VisualElementTransformData Default; //Field offset: 0x0
	public Matrix4x4 WorldTransform; //Field offset: 0x0
	public Matrix4x4 WorldTransformInverse; //Field offset: 0x40
	public Rect BoundingBox; //Field offset: 0x80
	public Rect WorldBoundingBox; //Field offset: 0x90
	internal VisualElementTransformFlags Flags; //Field offset: 0xA0

	private static VisualElementTransformData() { }

}

