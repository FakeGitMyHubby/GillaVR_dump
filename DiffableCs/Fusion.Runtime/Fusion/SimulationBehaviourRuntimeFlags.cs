namespace Fusion;

[Flags]
internal enum SimulationBehaviourRuntimeFlags : int
{
	IsGlobal = null,
	InSimulation = null,
	PendingRemoval = null,
	IsUnityDestroyed = null,
	IsUnityDisabled = null,
	SkipNextUpdate = null,
	SkipResimUpdate = null,
	ClearMask = null,
}

