namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsTransform
{
	public Vector2 position; //Field offset: 0x0
	public PhysicsRotate rotation; //Field offset: 0x8

	public PhysicsTransform() { }

	[IsReadOnly]
	public void GetPositionAndRotation(out Vector2 position, out PhysicsRotate rotation) { }

	[IsReadOnly]
	public override string ToString() { }

}

