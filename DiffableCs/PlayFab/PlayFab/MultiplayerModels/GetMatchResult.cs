namespace PlayFab.MultiplayerModels;

public class GetMatchResult : PlayFabResultCommon
{
	public string ArrangementString; //Field offset: 0x20
	public string MatchId; //Field offset: 0x28
	public List<MatchmakingPlayerWithTeamAssignment> Members; //Field offset: 0x30
	public List<string> RegionPreferences; //Field offset: 0x38
	public ServerDetails ServerDetails; //Field offset: 0x40

	public GetMatchResult() { }

}

