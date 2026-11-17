namespace Fusion;

public interface IPlayerJoined : Action<IVisualElementReferenceHandler>
{

	public void PlayerJoined(PlayerRef player) { }

}

