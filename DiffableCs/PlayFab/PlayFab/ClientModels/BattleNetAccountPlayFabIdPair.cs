namespace PlayFab.ClientModels;

public class BattleNetAccountPlayFabIdPair : PlayFabBaseModel
{
	public string BattleNetAccountId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public BattleNetAccountPlayFabIdPair() { }

}

