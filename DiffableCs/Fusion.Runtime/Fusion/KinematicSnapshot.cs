namespace Fusion;

public struct KinematicSnapshot
{
	public Vector3 WorldPosition; //Field offset: 0x0
	public Quaternion WorldRotation; //Field offset: 0xC
	public Vector3 LinearVelocity; //Field offset: 0x1C
	public Vector3 AngularVelocity; //Field offset: 0x28
	public bool IsSleeping; //Field offset: 0x34

	[IsReadOnly]
	public override string ToString() { }

}

