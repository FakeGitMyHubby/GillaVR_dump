namespace Fusion;

public interface IDespawned : Action<IRuntimePanel>
{

	public void Despawned(NetworkRunner runner, bool hasState) { }

}

