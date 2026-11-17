namespace UnityEngine;

internal enum CollisionPairEventFlags : ushort
{
	SolveContacts = null,
	ModifyContacts = null,
	NotifyTouchFound = null,
	NotifyTouchPersists = null,
	NotifyTouchLost = null,
	NotifyTouchCCD = null,
	NotifyThresholdForceFound = null,
	NotifyThresholdForcePersists = null,
	NotifyThresholdForceLost = null,
	NotifyContactPoint = null,
	DetectDiscreteContact = null,
	DetectCCDContact = null,
	PreSolverVelocity = null,
	PostSolverVelocity = null,
	ContactEventPose = null,
	NextFree = null,
	ContactDefault = null,
	TriggerDefault = null,
}

