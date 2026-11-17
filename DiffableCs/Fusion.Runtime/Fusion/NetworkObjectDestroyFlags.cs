namespace Fusion;

[Flags]
internal enum NetworkObjectDestroyFlags : int
{
	None = null,
	DestroyedByEngine = null,
	DestroyState = null,
	DestroyedByDespawn = null,
	DestroyedByShutdown = null,
	DestroyedByReplicator = null,
}

