namespace PlayFab.ClientModels;

public class UnlockContainerItemResult : PlayFabResultCommon
{
	public List<ItemInstance> GrantedItems; //Field offset: 0x20
	public string UnlockedItemInstanceId; //Field offset: 0x28
	public string UnlockedWithItemInstanceId; //Field offset: 0x30
	public Dictionary<string, uint> VirtualCurrency; //Field offset: 0x38

	public UnlockContainerItemResult() { }

}

