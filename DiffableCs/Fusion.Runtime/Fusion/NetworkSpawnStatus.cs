namespace Fusion;

public enum NetworkSpawnStatus : int
{
	Queued = null,
	Spawned = null,
	FailedToLoadPrefabSynchronously = null,
	FailedToCreateInstance = null,
	FailedClientCantSpawn = null,
	FailedLocalPlayerNotYetSet = null,
	FailedSimulationNotRunning = null,
}

