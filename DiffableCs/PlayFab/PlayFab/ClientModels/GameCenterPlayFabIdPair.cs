namespace PlayFab.ClientModels;

public class GameCenterPlayFabIdPair : PlayFabBaseModel
{
	public string GameCenterId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public GameCenterPlayFabIdPair() { }

}

