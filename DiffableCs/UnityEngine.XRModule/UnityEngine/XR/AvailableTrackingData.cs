namespace UnityEngine.XR;

[Flags]
internal enum AvailableTrackingData : int
{
	None = null,
	PositionAvailable = null,
	RotationAvailable = null,
	VelocityAvailable = null,
	AngularVelocityAvailable = null,
	AccelerationAvailable = null,
	AngularAccelerationAvailable = null,
}

