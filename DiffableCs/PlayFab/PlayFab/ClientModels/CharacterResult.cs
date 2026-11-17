namespace PlayFab.ClientModels;

public class CharacterResult : PlayFabBaseModel
{
	public string CharacterId; //Field offset: 0x10
	public string CharacterName; //Field offset: 0x18
	public string CharacterType; //Field offset: 0x20

	public CharacterResult() { }

}

