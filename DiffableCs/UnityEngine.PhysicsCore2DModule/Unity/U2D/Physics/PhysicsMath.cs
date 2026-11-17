namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsMath
{

	public static Quaternion AngularVelocityToQuaternion(float angularVelocity, float deltaTime, TransformPlane transformPlane) { }

	public static float Atan2(float y, float x) { }

	public static Vector3 Swizzle(Vector3 position, TransformPlane transformPlane = null) { }

	public static float ToDegrees(float radians) { }

	public static Vector3 ToPosition3D(Vector2 position, Vector3 reference, TransformPlane transformPlane = null) { }

	public static float ToRotation2D(Quaternion quaternion, TransformPlane transformPlane = null) { }

	public static Quaternion ToRotationFast3D(float angle, TransformPlane transformPlane = null) { }

	public static Quaternion ToRotationSlow3D(float angle, Quaternion reference, TransformPlane transformPlane = null) { }

}

