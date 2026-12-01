namespace Unity.U2D.Physics;

public struct PhysicsTransform
{
	public Vector2 position; //Field offset: 0x0
	public PhysicsRotate rotation; //Field offset: 0x8

	public PhysicsTransform() { }

	public void GetPositionAndRotation(out Vector2 position, out PhysicsRotate rotation) { }

	public override string ToString() { }

}

