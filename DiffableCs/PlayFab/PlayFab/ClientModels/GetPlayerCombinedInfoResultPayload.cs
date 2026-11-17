namespace PlayFab.ClientModels;

public class GetPlayerCombinedInfoResultPayload : PlayFabBaseModel
{
	public UserAccountInfo AccountInfo; //Field offset: 0x10
	public List<CharacterInventory> CharacterInventories; //Field offset: 0x18
	public List<CharacterResult> CharacterList; //Field offset: 0x20
	public PlayerProfileModel PlayerProfile; //Field offset: 0x28
	public List<StatisticValue> PlayerStatistics; //Field offset: 0x30
	public Dictionary<string, string> TitleData; //Field offset: 0x38
	public Dictionary<string, UserDataRecord> UserData; //Field offset: 0x40
	public uint UserDataVersion; //Field offset: 0x48
	public List<ItemInstance> UserInventory; //Field offset: 0x50
	public Dictionary<string, UserDataRecord> UserReadOnlyData; //Field offset: 0x58
	public uint UserReadOnlyDataVersion; //Field offset: 0x60
	public Dictionary<string, int> UserVirtualCurrency; //Field offset: 0x68
	public Dictionary<string, VirtualCurrencyRechargeTime> UserVirtualCurrencyRechargeTimes; //Field offset: 0x70

	public GetPlayerCombinedInfoResultPayload() { }

}

