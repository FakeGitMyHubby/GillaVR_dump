namespace PlayFab.ClientModels;

public class ConsumeItemResult : PlayFabResultCommon
{
	public string ItemInstanceId; //Field offset: 0x20
	public int RemainingUses; //Field offset: 0x28

	public ConsumeItemResult() { }

}

