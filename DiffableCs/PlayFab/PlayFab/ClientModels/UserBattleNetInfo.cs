namespace PlayFab.ClientModels;

public class UserBattleNetInfo : PlayFabBaseModel
{
	public string BattleNetAccountId; //Field offset: 0x10
	public string BattleNetBattleTag; //Field offset: 0x18

	public UserBattleNetInfo() { }

}

