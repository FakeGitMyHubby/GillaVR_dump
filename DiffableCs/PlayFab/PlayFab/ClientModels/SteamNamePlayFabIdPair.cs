namespace PlayFab.ClientModels;

public class SteamNamePlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string SteamName; //Field offset: 0x18

	public SteamNamePlayFabIdPair() { }

}

