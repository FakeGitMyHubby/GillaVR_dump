namespace PlayFab.ClientModels;

public class RewardAdActivityResult : PlayFabResultCommon
{
	public string AdActivityEventId; //Field offset: 0x20
	public List<string> DebugResults; //Field offset: 0x28
	public string PlacementId; //Field offset: 0x30
	public string PlacementName; //Field offset: 0x38
	public Nullable<int> PlacementViewsRemaining; //Field offset: 0x40
	public Nullable<double> PlacementViewsResetMinutes; //Field offset: 0x48
	public AdRewardResults RewardResults; //Field offset: 0x58

	public RewardAdActivityResult() { }

}

