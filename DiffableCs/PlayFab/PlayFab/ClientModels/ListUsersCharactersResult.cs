namespace PlayFab.ClientModels;

public class ListUsersCharactersResult : PlayFabResultCommon
{
	public List<CharacterResult> Characters; //Field offset: 0x20

	public ListUsersCharactersResult() { }

}

