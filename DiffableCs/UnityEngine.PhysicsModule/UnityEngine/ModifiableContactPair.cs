namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicsCollisionGeometry.h")]
[NativeHeader("Modules/Physics/PhysXContactModification.h")]
public struct ModifiableContactPair
{
	private nint actor; //Field offset: 0x0
	private nint otherActor; //Field offset: 0x8
	private nint shape; //Field offset: 0x10
	private nint otherShape; //Field offset: 0x18
	public Quaternion rotation; //Field offset: 0x20
	public Vector3 position; //Field offset: 0x30
	public Quaternion otherRotation; //Field offset: 0x3C
	public Vector3 otherPosition; //Field offset: 0x4C
	private int numContacts; //Field offset: 0x58
	private nint contacts; //Field offset: 0x60

}

