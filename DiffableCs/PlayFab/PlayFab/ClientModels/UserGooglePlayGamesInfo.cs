namespace PlayFab.ClientModels;

public class UserGooglePlayGamesInfo : PlayFabBaseModel
{
	public string GooglePlayGamesPlayerAvatarImageUrl; //Field offset: 0x10
	public string GooglePlayGamesPlayerDisplayName; //Field offset: 0x18
	public string GooglePlayGamesPlayerId; //Field offset: 0x20

	public UserGooglePlayGamesInfo() { }

}

