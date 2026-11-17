namespace PlayFab.MultiplayerModels;

public class MatchmakingPlayer : PlayFabBaseModel
{
	public MatchmakingPlayerAttributes Attributes; //Field offset: 0x10
	public EntityKey Entity; //Field offset: 0x18

	public MatchmakingPlayer() { }

}

