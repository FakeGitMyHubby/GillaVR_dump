namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromBattleNetAccountIdsResult : PlayFabResultCommon
{
	public List<BattleNetAccountPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromBattleNetAccountIdsResult() { }

}

