namespace PlayFab.ClientModels;

public class GetPlayerCombinedInfoRequestParams : PlayFabBaseModel
{
	public bool GetCharacterInventories; //Field offset: 0x10
	public bool GetCharacterList; //Field offset: 0x11
	public bool GetPlayerProfile; //Field offset: 0x12
	public bool GetPlayerStatistics; //Field offset: 0x13
	public bool GetTitleData; //Field offset: 0x14
	public bool GetUserAccountInfo; //Field offset: 0x15
	public bool GetUserData; //Field offset: 0x16
	public bool GetUserInventory; //Field offset: 0x17
	public bool GetUserReadOnlyData; //Field offset: 0x18
	public bool GetUserVirtualCurrency; //Field offset: 0x19
	public List<string> PlayerStatisticNames; //Field offset: 0x20
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x28
	public List<string> TitleDataKeys; //Field offset: 0x30
	public List<string> UserDataKeys; //Field offset: 0x38
	public List<string> UserReadOnlyDataKeys; //Field offset: 0x40

	public GetPlayerCombinedInfoRequestParams() { }

}

